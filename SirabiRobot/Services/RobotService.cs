using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SirabiRobot.Browser;
using SirabiRobot.Config;
using SirabiRobot.Data;
using SirabiRobot.Models;

namespace SirabiRobot.Services
{
    /// <summary>
    /// Implementación de <see cref="IRobotService"/>. Es el único componente que conoce y
    /// coordina la secuencia completa de negocio: sondeo de la base de datos, delegación en los
    /// managers de navegador para ejecutar el flujo de SIRABI, captura del PDF y actualización
    /// del resultado en SQL Server. Ningún manager individual conoce a los demás: toda la
    /// orquestación vive aquí (principio de responsabilidad única aplicado a nivel de servicio).
    /// </summary>
    public sealed class RobotService : IRobotService, IDisposable
    {
        private readonly IBrowserManager _navegador;
        private readonly ISessionManager _sesion;
        private readonly ISearchManager _busqueda;
        private readonly IPdfManager _pdf;
        private readonly IKeepAliveManager _keepAlive;
        private readonly IActaRepository _repositorio;
        private readonly SirabiOptions _opciones;
        private readonly ILogger<RobotService> _logger;

        private readonly object _bloqueoEstado = new();

        private CancellationTokenSource? _ctsCiclo;
        private Task? _tareaPolling;
        private Task? _tareaKeepAlive;

        private RobotState _estado = RobotState.Detenido;
        private volatile bool _pausado;
        private int _solicitudesPendientes;
        private string? _ultimaCadenaProcesada;
        private string? _ultimoPdfGenerado;
        private string? _ultimoError;

        /// <summary>
        /// Crea el orquestador a partir de todos los managers de navegador, el repositorio de
        /// datos, las opciones de configuración y el logger, todos inyectados por el
        /// contenedor de dependencias.
        /// </summary>
        public RobotService(
            IBrowserManager navegador,
            ISessionManager sesion,
            ISearchManager busqueda,
            IPdfManager pdf,
            IKeepAliveManager keepAlive,
            IActaRepository repositorio,
            IOptions<SirabiOptions> opciones,
            ILogger<RobotService> logger)
        {
            _navegador = navegador ?? throw new ArgumentNullException(nameof(navegador));
            _sesion = sesion ?? throw new ArgumentNullException(nameof(sesion));
            _busqueda = busqueda ?? throw new ArgumentNullException(nameof(busqueda));
            _pdf = pdf ?? throw new ArgumentNullException(nameof(pdf));
            _keepAlive = keepAlive ?? throw new ArgumentNullException(nameof(keepAlive));
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
            _opciones = opciones?.Value ?? throw new ArgumentNullException(nameof(opciones));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public event EventHandler<RobotStatus>? EstadoCambiado;

        /// <inheritdoc />
        public RobotState EstadoActual
        {
            get { lock (_bloqueoEstado) { return _estado; } }
        }

        #region Ciclo de vida público (Iniciar / Pausar / Reanudar / Detener)

        /// <inheritdoc />
        public async Task IniciarAsync(CancellationToken cancellationToken)
        {
            if (EstadoActual is not (RobotState.Detenido or RobotState.EsperandoSesion))
            {
                _logger.LogInformation("Se solicitó Iniciar pero el robot ya está en marcha; se ignora.");
                return;
            }

            _pausado = false;
            _ctsCiclo = new CancellationTokenSource();
            var token = _ctsCiclo.Token;

            await _navegador.ConectarAsync(cancellationToken).ConfigureAwait(false);

            CambiarEstado(RobotState.EsperandoSesionInicial);
            await _sesion.EsperarPantallaConsultaInicialAsync(cancellationToken).ConfigureAwait(false);

            CambiarEstado(RobotState.Escuchando);

            _tareaPolling = Task.Run(() => EjecutarCicloPollingAsync(token), CancellationToken.None);
            _tareaKeepAlive = Task.Run(() => EjecutarCicloKeepAliveAsync(token), CancellationToken.None);

            _logger.LogInformation("Robot iniciado correctamente. Ciclos de sondeo y keep-alive en marcha.");
        }

        /// <inheritdoc />
        public void Pausar()
        {
            if (EstadoActual is not (RobotState.Escuchando or RobotState.Procesando))
            {
                _logger.LogInformation("Se solicitó Pausar pero el robot no está activo; se ignora.");
                return;
            }

            _pausado = true;
            CambiarEstado(RobotState.Pausado);
            _logger.LogInformation("Robot pausado por el usuario.");
        }

        /// <inheritdoc />
        public void Reanudar()
        {
            if (EstadoActual != RobotState.Pausado)
            {
                _logger.LogInformation("Se solicitó Reanudar pero el robot no está pausado; se ignora.");
                return;
            }

            _pausado = false;
            CambiarEstado(RobotState.Escuchando);
            _logger.LogInformation("Robot reanudado por el usuario.");
        }

        /// <inheritdoc />
        public async Task DetenerAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deteniendo el robot (el navegador permanecerá abierto y la sesión intacta).");
            await DetenerCiclosInternoAsync().ConfigureAwait(false);
            _pausado = false;
            CambiarEstado(RobotState.Detenido);
        }

        #endregion

        #region Ciclos de fondo

        /// <summary>
        /// Ciclo principal: cada <see cref="SirabiOptions.IntervaloPollingSegundos"/> segundos,
        /// actualiza el conteo de pendientes, intenta recuperar la pantalla de Consulta y, si
        /// corresponde, toma y procesa la siguiente solicitud pendiente.
        /// </summary>
        private async Task EjecutarCicloPollingAsync(CancellationToken cancellationToken)
        {
            using var temporizador = new PeriodicTimer(TimeSpan.FromSeconds(_opciones.IntervaloPollingSegundos));

            try
            {
                while (await temporizador.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
                {
                    await ActualizarConteoPendientesAsync(cancellationToken).ConfigureAwait(false);

                    if (_pausado)
                    {
                        continue;
                    }

                    var sigueEnConsulta = await _sesion.IntentarRecuperarPantallaConsultaAsync(cancellationToken)
                        .ConfigureAwait(false);

                    if (!sigueEnConsulta)
                    {
                        await ManejarSesionExpiradaAsync().ConfigureAwait(false);
                        return;
                    }

                    var acta = await _repositorio.ObtenerYMarcarProcesandoAsync(cancellationToken).ConfigureAwait(false);
                    if (acta is null)
                    {
                        continue;
                    }

                    CambiarEstado(RobotState.Procesando);
                    await ProcesarActaAsync(acta, cancellationToken).ConfigureAwait(false);
                    CambiarEstado(RobotState.Escuchando);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Ciclo de sondeo detenido.");
            }
        }

        /// <summary>
        /// Ciclo de "keep alive": cada <see cref="SirabiOptions.IntervaloKeepAliveMinutos"/>
        /// minutos, genera actividad mínima sobre la sesión del navegador para evitar que expire.
        /// </summary>
        private async Task EjecutarCicloKeepAliveAsync(CancellationToken cancellationToken)
        {
            using var temporizador = new PeriodicTimer(TimeSpan.FromMinutes(_opciones.IntervaloKeepAliveMinutos));

            try
            {
                while (await temporizador.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
                {
                    try
                    {
                        await _keepAlive.EjecutarPulsoAsync(cancellationToken).ConfigureAwait(false);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        _logger.LogWarning(ex, "Falló el pulso de keep-alive; se reintentará en el siguiente ciclo.");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Ciclo de keep-alive detenido.");
            }
        }

        #endregion

        #region Procesamiento de una solicitud

        /// <summary>
        /// Ejecuta el flujo completo de descarga de un Acta Certificada para una solicitud
        /// tomada de la base de datos, garantizando que, ante cualquier error, la solicitud
        /// jamás se pierda: siempre queda reflejada en un estado terminal o recuperable.
        /// </summary>
        private async Task ProcesarActaAsync(ActaPendiente acta, CancellationToken cancellationToken)
        {
            var cronometro = Stopwatch.StartNew();

            try
            {
                _logger.LogInformation(
                    "Procesando Acta Id={Id} Cadena={Cadena} Intento={Intento}.",
                    acta.Id, acta.Cadena, acta.Intentos + 1);

                await _pdf.PrepararInterceptorDeBlobAsync(cancellationToken).ConfigureAwait(false);

                var encontrado = await _busqueda.EjecutarFlujoDescargaActaAsync(acta.Cadena, cancellationToken)
                    .ConfigureAwait(false);

                if (!encontrado)
                {
                    await _repositorio.MarcarNoEncontradoAsync(acta.Id, cancellationToken).ConfigureAwait(false);
                    _ultimaCadenaProcesada = acta.Cadena;

                    _logger.LogWarning(
                        "Acta Id={Id} Cadena={Cadena} No Encontrado. Tiempo={TiempoMs}ms.",
                        acta.Id, acta.Cadena, cronometro.ElapsedMilliseconds);
                    return;
                }

                var rutaPdf = await _pdf.EsperarBlobYGuardarPdfAsync(acta.Cadena, cancellationToken)
                    .ConfigureAwait(false);

                var bytesPdf = await File.ReadAllBytesAsync(rutaPdf, cancellationToken).ConfigureAwait(false);

                await _repositorio.MarcarDescargadoAsync(acta.Id, bytesPdf, cancellationToken).ConfigureAwait(false);

                _ultimaCadenaProcesada = acta.Cadena;
                _ultimoPdfGenerado = rutaPdf;

                _logger.LogInformation(
                    "Acta Id={Id} Cadena={Cadena} Descargado. PDF={RutaPdf} Tiempo={TiempoMs}ms.",
                    acta.Id, acta.Cadena, rutaPdf, cronometro.ElapsedMilliseconds);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _ultimoError = ex.Message;
                _ultimaCadenaProcesada = acta.Cadena;

                _logger.LogError(
                    ex,
                    "Error procesando Acta Id={Id} Cadena={Cadena}. Tiempo={TiempoMs}ms.",
                    acta.Id, acta.Cadena, cronometro.ElapsedMilliseconds);

                // Nunca se pierde la solicitud: si la causa raíz fue una sesión expirada a
                // media ejecución, se regresa a "Esperando Sesión" para reintentar más tarde;
                // en cualquier otro caso, se marca como Error incrementando los intentos.
                if (_navegador.EstaConectado && _sesion.SesionExpirada())
                {
                    await _repositorio.MarcarEsperandoSesionAsync(acta.Id, cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    await _repositorio.MarcarErrorAsync(acta.Id, ex.Message, cancellationToken).ConfigureAwait(false);
                }
            }
            finally
            {
                cronometro.Stop();
                await ActualizarConteoPendientesAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        #endregion

        #region Recuperación y manejo de sesión

        /// <summary>
        /// Reacciona a la expiración de la sesión deteniendo por completo los ciclos del robot,
        /// sin intentar resolver el CAPTCHA ni volver a iniciar sesión: solo el usuario puede
        /// restablecer la sesión y presionar nuevamente "Iniciar".
        /// </summary>
        /// <remarks>
        /// Este método se ejecuta DENTRO del propio ciclo de sondeo (<see cref="EjecutarCicloPollingAsync"/>),
        /// por lo que, a diferencia de <see cref="DetenerCiclosInternoAsync"/>, jamás debe esperar
        /// (<c>await</c>) a la finalización de <c>_tareaPolling</c>: eso provocaría que la tarea
        /// se esperara a sí misma (interbloqueo). Aquí solo se cancela el token compartido -lo
        /// que también detiene el ciclo de keep-alive- y se espera exclusivamente a que ESE
        /// ciclo, distinto, finalice; el ciclo de sondeo termina por sí solo al retornar
        /// inmediatamente después de invocar este método.
        /// </remarks>
        private async Task ManejarSesionExpiradaAsync()
        {
            _logger.LogWarning(
                "Se detectó expiración de la sesión de SIRABI. El robot se detendrá y esperará " +
                "a que el usuario vuelva a iniciar sesión manualmente y presione Iniciar.");

            CambiarEstado(RobotState.EsperandoSesion);

            _ctsCiclo?.Cancel();

            try
            {
                if (_tareaKeepAlive is not null)
                {
                    await _tareaKeepAlive.ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException)
            {
                // Cancelación cooperativa esperada: no representa un error.
            }

            _ctsCiclo?.Dispose();
            _ctsCiclo = null;
            _tareaPolling = null;
            _tareaKeepAlive = null;
        }

        /// <summary>
        /// Cancela y espera la finalización ordenada de los ciclos de fondo, sin tocar en
        /// ningún momento la instancia del navegador.
        /// </summary>
        private async Task DetenerCiclosInternoAsync()
        {
            if (_ctsCiclo is null)
            {
                return;
            }

            _ctsCiclo.Cancel();

            try
            {
                if (_tareaPolling is not null)
                {
                    await _tareaPolling.ConfigureAwait(false);
                }

                if (_tareaKeepAlive is not null)
                {
                    await _tareaKeepAlive.ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException)
            {
                // Cancelación cooperativa esperada: no representa un error.
            }
            finally
            {
                _ctsCiclo.Dispose();
                _ctsCiclo = null;
                _tareaPolling = null;
                _tareaKeepAlive = null;
            }
        }

        #endregion

        #region Notificación de estado hacia la interfaz

        /// <summary>
        /// Actualiza el conteo de solicitudes pendientes consultando la base de datos y
        /// notifica el nuevo estado a los suscriptores.
        /// </summary>
        private async Task ActualizarConteoPendientesAsync(CancellationToken cancellationToken)
        {
            try
            {
                _solicitudesPendientes = await _repositorio.ContarPendientesAsync(cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "No se pudo actualizar el conteo de solicitudes pendientes.");
            }

            NotificarEstado();
        }

        /// <summary>
        /// Actualiza el estado interno de la máquina de estados y notifica el cambio.
        /// </summary>
        private void CambiarEstado(RobotState nuevoEstado)
        {
            lock (_bloqueoEstado)
            {
                _estado = nuevoEstado;
            }

            _logger.LogInformation("Cambio de estado del robot: {Estado}.", nuevoEstado);
            NotificarEstado();
        }

        /// <summary>
        /// Construye una fotografía inmutable del estado actual y la publica mediante
        /// <see cref="EstadoCambiado"/>.
        /// </summary>
        private void NotificarEstado()
        {
            var estadoActual = new RobotStatus
            {
                Estado = EstadoActual,
                NavegadorConectado = _navegador.EstaConectado,
                SesionActiva = ConsultarSesionActivaDeFormaSegura(),
                SolicitudesPendientes = _solicitudesPendientes,
                UltimaCadenaProcesada = _ultimaCadenaProcesada,
                UltimoPdfGenerado = _ultimoPdfGenerado,
                UltimoError = _ultimoError,
                MarcaDeTiempo = DateTime.Now
            };

            EstadoCambiado?.Invoke(this, estadoActual);
        }

        /// <summary>
        /// Consulta si la sesión está activa sin lanzar excepciones, útil para construir el
        /// reporte de estado en cualquier momento del ciclo de vida del robot.
        /// </summary>
        private bool ConsultarSesionActivaDeFormaSegura()
        {
            if (!_navegador.EstaConectado)
            {
                return false;
            }

            try
            {
                return !_sesion.SesionExpirada();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudo determinar el estado de la sesión.");
                return false;
            }
        }

        #endregion

        #region IDisposable

        /// <summary>
        /// Libera únicamente los recursos administrados por este servicio (el token de
        /// cancelación de sus propios ciclos). Deliberadamente NO cierra ni libera el
        /// WebDriver: esa responsabilidad nunca pertenece a este servicio.
        /// </summary>
        public void Dispose()
        {
            _ctsCiclo?.Cancel();
            _ctsCiclo?.Dispose();
            _ctsCiclo = null;
        }

        #endregion
    }
}
