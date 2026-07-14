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
    /// Implementación de <see cref="ISearchManager"/>. Orquesta, paso a paso, la secuencia de
    /// clics y capturas de texto exigida por la pantalla de Consulta de SIRABI para llegar
    /// hasta el punto en que el sistema genera el PDF del Acta Certificada como un Blob de
    /// JavaScript. Cada espera se realiza con <see cref="WebDriverWait"/>, nunca con
    /// <c>Thread.Sleep</c>.
    /// </summary>
    public sealed class SearchManager : ISearchManager
    {
        private readonly IBrowserManager _navegador;
        private readonly SirabiOptions _opciones;
        private readonly ILogger<SearchManager> _logger;

        /// <summary>
        /// Crea el manejador de búsqueda a partir del administrador del navegador, las opciones
        /// de configuración (folio fijo, timeouts) y el logger inyectado por el contenedor de DI.
        /// </summary>
        public SearchManager(IBrowserManager navegador, IOptions<SirabiOptions> opciones, ILogger<SearchManager> logger)
        {
            _navegador = navegador ?? throw new ArgumentNullException(nameof(navegador));
            _opciones = opciones?.Value ?? throw new ArgumentNullException(nameof(opciones));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public async Task<bool> EjecutarFlujoDescargaActaAsync(string cadena, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(cadena))
            {
                throw new ArgumentException("La Cadena a buscar no puede ser nula ni vacía.", nameof(cadena));
            }

            // Todo el flujo de Selenium es síncrono por naturaleza (WebDriverWait bloquea el
            // hilo que lo invoca); se ejecuta completo dentro de un único Task.Run para no
            // bloquear al llamador asíncrono (RobotService) ni al hilo de UI.
            return await Task.Run(() => EjecutarFlujoSincronico(cadena, cancellationToken), cancellationToken)
                .ConfigureAwait(false);
        }

        #region Flujo síncrono paso a paso

        private bool EjecutarFlujoSincronico(string cadena, CancellationToken cancellationToken)
        {
            var driver = _navegador.ObtenerDriver();
            var espera = CrearEspera(driver);

            CapturarCadenaYBuscar(driver, espera, cadena);
            cancellationToken.ThrowIfCancellationRequested();

            if (!EsperarResultadoBusqueda(espera))
            {
                _logger.LogWarning("La Cadena {Cadena} no arrojó resultados en SIRABI.", cadena);
                return false;
            }

            cancellationToken.ThrowIfCancellationRequested();
            AbrirMenuOpciones(espera);

            cancellationToken.ThrowIfCancellationRequested();
            SeleccionarCertificacion(espera);

            cancellationToken.ThrowIfCancellationRequested();
            CompletarModalFolio(driver, espera);

            cancellationToken.ThrowIfCancellationRequested();
            ClicEnDescargarActaCertificada(espera);

            cancellationToken.ThrowIfCancellationRequested();
            SeleccionarFormaValorada(espera);

            _logger.LogInformation(
                "Flujo de generación del Acta Certificada completado para la Cadena {Cadena}.", cadena);

            return true;
        }

        /// <summary>
        /// Llena el campo Cadena de la pantalla de Consulta y presiona el botón de búsqueda.
        /// </summary>
        private static void CapturarCadenaYBuscar(IWebDriver driver, WebDriverWait espera, string cadena)
        {
            var campoCadena = espera.Until(d => d.FindElement(SirabiSelectors.InputCadena));
            campoCadena.Clear();
            campoCadena.SendKeys(cadena);

            var botonBuscar = driver.FindElement(SirabiSelectors.BotonBuscarCadena);
            botonBuscar.Click();
        }

        /// <summary>
        /// Espera a que aparezca el botón del menú de opciones del resultado, señal de que la
        /// búsqueda encontró una coincidencia. Si expira el tiempo de espera, se interpreta
        /// como que la Cadena no arrojó resultados.
        /// </summary>
        private bool EsperarResultadoBusqueda(WebDriverWait espera)
        {
            try
            {
                espera.Until(d => d.FindElements(SirabiSelectors.BotonMenuOpciones).Any(e => e.Displayed));
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        /// <summary>
        /// Abre el menú desplegable de opciones del resultado encontrado.
        /// </summary>
        private static void AbrirMenuOpciones(WebDriverWait espera)
        {
            var botonMenu = espera.Until(d => d.FindElement(SirabiSelectors.BotonMenuOpciones));
            botonMenu.Click();
        }

        /// <summary>
        /// Selecciona la opción "Certificación" del menú, localizándola por su texto visible.
        /// </summary>
        private static void SeleccionarCertificacion(WebDriverWait espera)
        {
            var enlaceCertificacion = espera.Until(d => d.FindElement(SirabiSelectors.EnlaceCertificacion));
            enlaceCertificacion.Click();
        }

        /// <summary>
        /// Espera el modal de folio, captura siempre el valor fijo de negocio "7" y confirma.
        /// </summary>
        private void CompletarModalFolio(IWebDriver driver, WebDriverWait espera)
        {
            espera.Until(d => d.FindElements(SirabiSelectors.ModalVisible).Any(e => e.Displayed));

            var campoFolio = espera.Until(d => d.FindElement(SirabiSelectors.InputFolio));
            campoFolio.Clear();
            campoFolio.SendKeys(_opciones.FolioActaCertificada);

            var botonAceptar = driver.FindElement(SirabiSelectors.BotonAceptarFolio);
            botonAceptar.Click();
        }

        /// <summary>
        /// Espera la vista previa del Acta y presiona el botón "Acta Certificada PDF".
        /// </summary>
        private static void ClicEnDescargarActaCertificada(WebDriverWait espera)
        {
            var botonDescargar = espera.Until(d => d.FindElement(SirabiSelectors.BotonDescargarPdfActa));
            botonDescargar.Click();
        }

        /// <summary>
        /// Selecciona la opción "Forma Valorada", localizándola por su texto visible, paso
        /// final que dispara en SIRABI la generación del Blob del PDF sobre papel valorado.
        /// </summary>
        private static void SeleccionarFormaValorada(WebDriverWait espera)
        {
            var enlaceFormaValorada = espera.Until(d => d.FindElement(SirabiSelectors.EnlaceFormaValorada));
            enlaceFormaValorada.Click();
        }

        /// <summary>
        /// Crea una espera explícita configurada con el timeout definido en la configuración,
        /// ignorando errores transitorios de referencia obsoleta a elementos del DOM.
        /// </summary>
        private WebDriverWait CrearEspera(IWebDriver driver)
        {
            var espera = new WebDriverWait(driver, TimeSpan.FromSeconds(_opciones.TimeoutSeleniumSegundos));
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            return espera;
        }

        #endregion
    }
}
