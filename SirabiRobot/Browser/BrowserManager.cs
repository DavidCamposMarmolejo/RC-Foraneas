using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using SirabiRobot.Config;

namespace SirabiRobot.Browser
{
    /// <summary>
    /// Implementación de <see cref="IBrowserManager"/> que adjunta Selenium a una instancia de
    /// Microsoft Edge ya abierta por el usuario mediante el protocolo de depuración remota
    /// (DevTools Protocol). Requisito operativo: el usuario debe iniciar Edge manualmente con
    /// el parámetro <c>--remote-debugging-port</c> igual al puerto configurado en
    /// <see cref="SirabiOptions.EdgeDebuggerAddress"/> (por ejemplo
    /// <c>msedge.exe --remote-debugging-port=9222 --user-data-dir="C:\EdgeSirabi"</c>) e iniciar
    /// sesión manualmente resolviendo el CAPTCHA antes de presionar "Iniciar" en la aplicación.
    /// </summary>
    /// <remarks>
    /// Esta clase, deliberadamente, NO implementa <see cref="IDisposable"/> sobre el WebDriver.
    /// Llamar a <c>IWebDriver.Quit()</c> o <c>IWebDriver.Dispose()</c> finalizaría la sesión de
    /// Edge y cerraría el navegador, lo cual está expresamente prohibido por el requisito de
    /// negocio de que el robot nunca cierre el navegador ni interrumpa la sesión del usuario.
    /// </remarks>
    public sealed class BrowserManager : IBrowserManager
    {
        private readonly SirabiOptions _opciones;
        private readonly ILogger<BrowserManager> _logger;
        private readonly object _bloqueoDriver = new();
        private IWebDriver? _driver;

        /// <summary>
        /// Crea el manejador del navegador a partir de las opciones de configuración
        /// (puerto de depuración remota) y el logger inyectado por el contenedor de DI.
        /// </summary>
        public BrowserManager(IOptions<SirabiOptions> opciones, ILogger<BrowserManager> logger)
        {
            _opciones = opciones?.Value ?? throw new ArgumentNullException(nameof(opciones));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public bool EstaConectado
        {
            get
            {
                lock (_bloqueoDriver)
                {
                    return _driver is not null;
                }
            }
        }

        /// <inheritdoc />
        public async Task ConectarAsync(CancellationToken cancellationToken)
        {
            if (EstaConectado)
            {
                _logger.LogInformation("El BrowserManager ya está conectado; se omite una nueva conexión.");
                return;
            }

            _logger.LogInformation(
                "Adjuntando Selenium a la instancia de Edge en {DebuggerAddress}...",
                _opciones.EdgeDebuggerAddress);

            // La construcción de EdgeDriver es una operación síncrona y bloqueante (realiza el
            // handshake con msedgedriver.exe y con el navegador vía DevTools Protocol). Se
            // despacha a un hilo de fondo mediante Task.Run para preservar la naturaleza
            // asíncrona exigida por la arquitectura y no congelar el hilo de UI de WinForms.
            var nuevoDriver = await Task.Run(() => CrearDriverAdjuntadoASesionExistente(), cancellationToken)
                .ConfigureAwait(false);

            lock (_bloqueoDriver)
            {
                _driver = nuevoDriver;
            }

            _logger.LogInformation(
                "Selenium adjuntado correctamente a Edge. Título de la pestaña activa: {Titulo}",
                nuevoDriver.Title);
        }

        /// <inheritdoc />
        public IWebDriver ObtenerDriver()
        {
            lock (_bloqueoDriver)
            {
                return _driver ?? throw new InvalidOperationException(
                    "El BrowserManager aún no está conectado a Edge. Debe invocarse ConectarAsync primero.");
            }
        }

        /// <inheritdoc />
        public bool VerificarConexionActiva()
        {
            try
            {
                var driver = ObtenerDriver();

                // Leer la URL actual es una operación trivial y de solo lectura: si la sesión
                // del navegador ya no existe, Selenium lanzará una WebDriverException.
                _ = driver.Url;
                return true;
            }
            catch (WebDriverException ex)
            {
                _logger.LogWarning(ex, "La sesión del navegador dejó de responder.");
                return false;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Se intentó verificar la conexión antes de conectar el navegador.");
                return false;
            }
        }

        /// <summary>
        /// Construye el <see cref="EdgeDriver"/> configurado para adjuntarse a la sesión de
        /// Edge existente en lugar de lanzar una ventana nueva.
        /// </summary>
        private IWebDriver CrearDriverAdjuntadoASesionExistente()
        {
            var edgeOptions = new EdgeOptions
            {
                // Al establecer DebuggerAddress, Selenium no abre un nuevo proceso de Edge:
                // el driver se conecta al navegador que el usuario ya tiene abierto y
                // autenticado en ese puerto de depuración remota.
                DebuggerAddress = _opciones.EdgeDebuggerAddress
            };

            return new EdgeDriver(edgeOptions);
        }
    }
}
