using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SirabiRobot.Browser.Selectors;
using SirabiRobot.Config;

namespace SirabiRobot.Browser
{
    /// <summary>
    /// Implementación de <see cref="ISessionManager"/> encargada de vigilar en qué pantalla de
    /// SIRABI se encuentra el navegador y de intentar recuperaciones no invasivas (cerrar
    /// modales huérfanos, regresar a Consulta). Cuando detecta expiración de sesión, se limita
    /// a reportarlo: nunca intenta autenticar ni resolver el CAPTCHA.
    /// </summary>
    public sealed class SessionManager : ISessionManager
    {
        private readonly IBrowserManager _navegador;
        private readonly SirabiOptions _opciones;
        private readonly ILogger<SessionManager> _logger;

        /// <summary>
        /// Crea el vigilante de sesión a partir del administrador del navegador, las opciones
        /// de configuración (timeouts) y el logger inyectado por el contenedor de DI.
        /// </summary>
        public SessionManager(IBrowserManager navegador, IOptions<SirabiOptions> opciones, ILogger<SessionManager> logger)
        {
            _navegador = navegador ?? throw new ArgumentNullException(nameof(navegador));
            _opciones = opciones?.Value ?? throw new ArgumentNullException(nameof(opciones));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #region Detección de estado

        /// <inheritdoc />
        public bool EstaEnPantallaConsulta()
        {
            var driver = _navegador.ObtenerDriver();

            // FindElements (plural) nunca lanza excepción si no encuentra coincidencias:
            // simplemente devuelve una colección vacía, lo cual es ideal para una comprobación
            // de estado que se ejecuta constantemente sin generar ruido en los logs.
            return driver.FindElements(SirabiSelectors.InputCadena).Any(elemento => elemento.Displayed);
        }

        /// <inheritdoc />
        public bool SesionExpirada()
        {
            var driver = _navegador.ObtenerDriver();

            var urlIndicaLogin = driver.Url?.Contains(
                SirabiSelectors.FragmentoUrlLogin, StringComparison.OrdinalIgnoreCase) == true;

            var existeCampoPassword = driver.FindElements(SirabiSelectors.InputPassword).Any();

            return urlIndicaLogin || (existeCampoPassword && !EstaEnPantallaConsulta());
        }

        /// <inheritdoc />
        public bool ExisteModalAbierto()
        {
            var driver = _navegador.ObtenerDriver();
            return driver.FindElements(SirabiSelectors.ModalVisible).Any();
        }

        #endregion

        #region Espera inicial (sin tocar login ni CAPTCHA)

        /// <inheritdoc />
        public async Task EsperarPantallaConsultaInicialAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Esperando a que el usuario inicie sesión manualmente, resuelva el CAPTCHA y " +
                "deje SIRABI posicionado en la pantalla de Consulta...");

            // Esta espera no tiene un límite de tiempo fijo (el usuario puede tardar minutos u
            // horas en autenticarse), por lo que no es apropiado un WebDriverWait con timeout
            // corto. Se usa un PeriodicTimer -no Thread.Sleep- para sondear el estado cada
            // pocos segundos de forma cooperativa y cancelable.
            using var temporizador = new PeriodicTimer(TimeSpan.FromSeconds(_opciones.IntervaloPollingSegundos));

            while (!EstaEnPantallaConsulta())
            {
                cancellationToken.ThrowIfCancellationRequested();
                await temporizador.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false);
            }

            _logger.LogInformation("Pantalla de Consulta detectada. El robot iniciará su ciclo de trabajo.");
        }

        #endregion

        #region Recuperación automática

        /// <inheritdoc />
        public async Task<bool> IntentarRecuperarPantallaConsultaAsync(CancellationToken cancellationToken)
        {
            if (ExisteModalAbierto())
            {
                await CerrarModalAsync(cancellationToken).ConfigureAwait(false);
            }

            if (SesionExpirada())
            {
                _logger.LogWarning(
                    "Se detectó expiración de la sesión de SIRABI. El robot se detendrá y " +
                    "esperará a que el usuario vuelva a iniciar sesión manualmente.");
                return false;
            }

            if (!EstaEnPantallaConsulta())
            {
                _logger.LogWarning(
                    "El navegador no está en la pantalla de Consulta. Intentando regresar automáticamente...");

                await Task.Run(() => _navegador.ObtenerDriver().Navigate().Back(), cancellationToken)
                    .ConfigureAwait(false);

                await EsperarElementoVisibleAsync(SirabiSelectors.InputCadena, cancellationToken)
                    .ConfigureAwait(false);
            }

            return EstaEnPantallaConsulta();
        }

        /// <summary>
        /// Cierra el modal actualmente visible, ya sea mediante su botón de cierre estándar o,
        /// si este no está disponible, enviando la tecla Escape al documento.
        /// </summary>
        private async Task CerrarModalAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Cerrando modal huérfano detectado en pantalla.");

            await Task.Run(() =>
            {
                var driver = _navegador.ObtenerDriver();
                var botonesCerrar = driver.FindElements(SirabiSelectors.BotonCerrarModal);

                if (botonesCerrar.Count > 0 && botonesCerrar[0].Displayed)
                {
                    botonesCerrar[0].Click();
                }
                else
                {
                    // No hay botón de cierre visible: se envía Escape como mecanismo de respaldo,
                    // sin depender de coordenadas del mouse ni de capturas de pantalla.
                    new OpenQA.Selenium.Interactions.Actions(driver).SendKeys(Keys.Escape).Perform();
                }
            }, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Espera, mediante <see cref="WebDriverWait"/>, a que el elemento localizado por
        /// <paramref name="localizador"/> esté presente y visible.
        /// </summary>
        private async Task EsperarElementoVisibleAsync(By localizador, CancellationToken cancellationToken)
        {
            await Task.Run(() =>
            {
                var espera = new WebDriverWait(
                    _navegador.ObtenerDriver(),
                    TimeSpan.FromSeconds(_opciones.TimeoutSeleniumSegundos));

                espera.Until(driver => driver.FindElements(localizador).Any(elemento => elemento.Displayed));
            }, cancellationToken).ConfigureAwait(false);
        }

        #endregion
    }
}
