using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.Logging;
using SirabiRobot.Services;

namespace SirabiRobot
{
    /// <summary>
    /// Formulario principal de SirabiRobot. Actúa como una vista pasiva: no contiene lógica de
    /// negocio ni de automatización, únicamente refleja el estado publicado por
    /// <see cref="IRobotService"/> y traduce los clics de los botones en llamadas a dicho
    /// servicio. El formulario jamás cierra el navegador de Edge, ni siquiera al cerrarse a sí
    /// mismo: únicamente detiene los ciclos de sondeo y de "keep alive" del robot.
    /// </summary>
    public partial class FrmPrincipal : Form
    {
        private readonly IRobotService _robotService;
        private readonly ILogger<FrmPrincipal> _logger;
        private readonly CancellationTokenSource _ctsFormulario = new();
        private bool _cierreConfirmado;

        /// <summary>
        /// Crea el formulario principal a partir del orquestador del robot y el logger,
        /// inyectados por el contenedor de dependencias.
        /// </summary>
        public FrmPrincipal(IRobotService robotService, ILogger<FrmPrincipal> logger)
        {
            InitializeComponent();

            _robotService = robotService ?? throw new ArgumentNullException(nameof(robotService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _robotService.EstadoCambiado += RobotService_EstadoCambiado;

            ActualizarBotonesSegunEstado(RobotState.Detenido);
        }

        #region Eventos de los botones

        /// <summary>
        /// Inicia el robot: adjunta el navegador y comienza a esperar que el usuario complete
        /// manualmente el inicio de sesión.
        /// </summary>
        private async void btnIniciar_Click(object sender, EventArgs e)
        {
            btnIniciar.Enabled = false;

            try
            {
                await _robotService.IniciarAsync(_ctsFormulario.Token).ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al iniciar el robot desde la interfaz de usuario.");
                MostrarError("No fue posible iniciar el robot. Revise el archivo de log para más detalle.");
                btnIniciar.Enabled = true;
            }
        }

        /// <summary>
        /// Pausa el procesamiento de nuevas solicitudes sin desconectar el navegador.
        /// </summary>
        private void btnPausar_Click(object sender, EventArgs e)
        {
            _robotService.Pausar();
        }

        /// <summary>
        /// Reanuda el procesamiento de solicitudes previamente pausado.
        /// </summary>
        private void btnReanudar_Click(object sender, EventArgs e)
        {
            _robotService.Reanudar();
        }

        /// <summary>
        /// Solicita el cierre de la aplicación. La detención ordenada del robot se realiza en
        /// <see cref="OnFormClosing"/> para centralizar la lógica sin importar si el cierre se
        /// originó por este botón o por el botón de cierre nativo de la ventana.
        /// </summary>
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        #region Recepción del estado del robot (con mercadeo al hilo de UI)

        /// <summary>
        /// Manejador del evento de cambio de estado del robot. Como puede originarse en un
        /// hilo de fondo, mercadea la actualización al hilo de UI antes de tocar los controles.
        /// </summary>
        private void RobotService_EstadoCambiado(object? sender, RobotStatus estado)
        {
            if (IsDisposed)
            {
                return;
            }

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(() => AplicarEstado(estado)));
                }
                catch (ObjectDisposedException)
                {
                    // El formulario pudo haberse cerrado mientras se mercadeaba la actualización.
                }

                return;
            }

            AplicarEstado(estado);
        }

        /// <summary>
        /// Refleja en los controles del formulario una fotografía de estado del robot.
        /// </summary>
        private void AplicarEstado(RobotStatus estado)
        {
            lblEstadoRobot.Text = ObtenerTextoEstado(estado.Estado);

            lblEstadoNavegador.Text = estado.NavegadorConectado ? "Conectado" : "Desconectado";
            lblEstadoNavegador.ForeColor = estado.NavegadorConectado ? Color.DarkGreen : Color.DarkRed;

            lblEstadoSesion.Text = estado.SesionActiva ? "Activa" : "Inactiva / Expirada";
            lblEstadoSesion.ForeColor = estado.SesionActiva ? Color.DarkGreen : Color.DarkRed;

            lblSolicitudesPendientes.Text = estado.SolicitudesPendientes.ToString();
            lblUltimaCadenaProcesada.Text = estado.UltimaCadenaProcesada ?? "(ninguna)";
            lblUltimoPdfGenerado.Text = estado.UltimoPdfGenerado ?? "(ninguno)";
            lblUltimoError.Text = estado.UltimoError ?? "(sin errores)";

            ActualizarBotonesSegunEstado(estado.Estado);
        }

        /// <summary>
        /// Traduce el estado interno del robot a un texto legible para el operador.
        /// </summary>
        private static string ObtenerTextoEstado(RobotState estado) => estado switch
        {
            RobotState.Detenido => "Detenido",
            RobotState.EsperandoSesionInicial => "Esperando inicio de sesión manual...",
            RobotState.Escuchando => "Escuchando solicitudes",
            RobotState.Procesando => "Procesando Acta",
            RobotState.Pausado => "Pausado",
            RobotState.EsperandoSesion => "Sesión expirada - esperando reautenticación",
            _ => estado.ToString()
        };

        /// <summary>
        /// Habilita o deshabilita cada botón según las transiciones válidas de la máquina de
        /// estados del robot, evitando que el operador dispare acciones fuera de contexto.
        /// </summary>
        private void ActualizarBotonesSegunEstado(RobotState estado)
        {
            btnIniciar.Enabled = estado is RobotState.Detenido or RobotState.EsperandoSesion;
            btnPausar.Enabled = estado is RobotState.Escuchando or RobotState.Procesando;
            btnReanudar.Enabled = estado == RobotState.Pausado;
        }

        /// <summary>
        /// Muestra un mensaje de error al operador mediante un cuadro de diálogo estándar.
        /// </summary>
        private void MostrarError(string mensaje)
        {
            MessageBox.Show(this, mensaje, "SirabiRobot", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion

        #region Cierre ordenado del formulario

        /// <summary>
        /// Intercepta el cierre del formulario (ya sea por el botón "Salir" o por el botón
        /// nativo de la ventana) para detener ordenadamente los ciclos del robot antes de
        /// cerrar. El navegador de Edge NUNCA se cierra desde aquí.
        /// </summary>
        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            if (_cierreConfirmado)
            {
                base.OnFormClosing(e);
                return;
            }

            // Se cancela el cierre inmediato para poder detener el robot de forma asíncrona y
            // ordenada; una vez completado, se vuelve a solicitar el cierre del formulario.
            e.Cancel = true;

            try
            {
                await _robotService.DetenerAsync(CancellationToken.None).ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al detener el robot durante el cierre del formulario.");
            }
            finally
            {
                _robotService.EstadoCambiado -= RobotService_EstadoCambiado;
                _ctsFormulario.Cancel();
                _cierreConfirmado = true;
                Close();
            }
        }

        #endregion
    }
}
