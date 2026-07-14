using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using OpenQA.Selenium;

namespace SirabiRobot.Browser
{
    /// <summary>
    /// Implementación de <see cref="IKeepAliveManager"/>. Ejecuta un pequeño script que genera
    /// actividad sintética en el documento (un evento de DOM personalizado y una lectura de
    /// propiedad) sin modificar la interfaz visible, sin navegar y sin ejecutar búsquedas,
    /// únicamente con el propósito de reiniciar cualquier temporizador de inactividad de SIRABI.
    /// </summary>
    public sealed class KeepAliveManager : IKeepAliveManager
    {
        private readonly IBrowserManager _navegador;
        private readonly ILogger<KeepAliveManager> _logger;

        /// <summary>
        /// Script de pulso: dispara un evento personalizado sobre <c>document</c> y lee una
        /// propiedad de solo lectura. No modifica el DOM visible, no navega y no envía peticiones.
        /// </summary>
        private const string ScriptPulsoKeepAlive = """
            (function () {
                document.dispatchEvent(new Event('sirabi-robot-keepalive'));
                void document.title;
            })();
            """;

        /// <summary>
        /// Crea el manejador de "keep alive" a partir del administrador del navegador y el
        /// logger inyectado por el contenedor de DI.
        /// </summary>
        public KeepAliveManager(IBrowserManager navegador, ILogger<KeepAliveManager> logger)
        {
            _navegador = navegador ?? throw new ArgumentNullException(nameof(navegador));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public async Task EjecutarPulsoAsync(CancellationToken cancellationToken)
        {
            await Task.Run(() =>
            {
                var ejecutorJs = (IJavaScriptExecutor)_navegador.ObtenerDriver();
                ejecutorJs.ExecuteScript(ScriptPulsoKeepAlive);
            }, cancellationToken).ConfigureAwait(false);

            _logger.LogDebug("Pulso de keep-alive ejecutado sobre la sesión de SIRABI.");
        }
    }
}
