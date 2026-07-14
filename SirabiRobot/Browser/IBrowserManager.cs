using System.Threading;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace SirabiRobot.Browser
{
    /// <summary>
    /// Contrato para la gestión del ciclo de vida de la conexión de Selenium con la instancia
    /// de Microsoft Edge que el usuario dejó abierta y autenticada manualmente. Ninguna
    /// implementación de esta interfaz debe iniciar sesión, resolver CAPTCHA ni cerrar el
    /// navegador: esas acciones están fuera del alcance del robot por requisito de negocio.
    /// </summary>
    public interface IBrowserManager
    {
        /// <summary>
        /// Indica si Selenium ya está adjuntado a una instancia de Edge.
        /// </summary>
        bool EstaConectado { get; }

        /// <summary>
        /// Adjunta el WebDriver a la instancia de Edge ya abierta por el usuario, utilizando
        /// el puerto de depuración remota configurado. No navega, no inicia sesión y no abre
        /// una ventana nueva: reutiliza la sesión existente tal como la dejó el usuario.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task ConectarAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Obtiene la instancia activa de <see cref="IWebDriver"/>.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">
        /// Se lanza si aún no se ha invocado <see cref="ConectarAsync"/> exitosamente.
        /// </exception>
        IWebDriver ObtenerDriver();

        /// <summary>
        /// Verifica, mediante una operación trivial sobre el WebDriver, si la sesión del
        /// navegador sigue respondiendo. No lanza excepciones: cualquier fallo se traduce
        /// en <see langword="false"/> para que la capa que orquesta el robot decida cómo actuar.
        /// </summary>
        bool VerificarConexionActiva();
    }
}
