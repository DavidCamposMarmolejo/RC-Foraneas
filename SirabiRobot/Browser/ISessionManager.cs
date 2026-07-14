using System.Threading;
using System.Threading.Tasks;

namespace SirabiRobot.Browser
{
    /// <summary>
    /// Contrato para la vigilancia y recuperación del estado de la sesión y de la pantalla de
    /// SIRABI dentro del navegador. Ninguna implementación debe, bajo ninguna circunstancia,
    /// intentar iniciar sesión ni resolver el CAPTCHA: cuando la sesión expira, el único
    /// comportamiento permitido es detener el robot y esperar la intervención manual del usuario.
    /// </summary>
    public interface ISessionManager
    {
        /// <summary>
        /// Indica si el navegador se encuentra actualmente en la pantalla de Consulta
        /// (presencia del campo de captura de la Cadena).
        /// </summary>
        bool EstaEnPantallaConsulta();

        /// <summary>
        /// Indica si la sesión de SIRABI parece haber expirado (por ejemplo, redirección a la
        /// pantalla de autenticación).
        /// </summary>
        bool SesionExpirada();

        /// <summary>
        /// Indica si hay un modal de Bootstrap visible en la página actual.
        /// </summary>
        bool ExisteModalAbierto();

        /// <summary>
        /// Espera, sin límite de tiempo y sin tocar ningún campo de autenticación, a que el
        /// usuario complete manualmente el inicio de sesión, resuelva el CAPTCHA y deje SIRABI
        /// posicionado en la pantalla de Consulta. Se usa únicamente al arrancar el robot.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task EsperarPantallaConsultaInicialAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Intenta recuperar automáticamente la pantalla de Consulta: cierra cualquier modal
        /// huérfano y, si el navegador quedó en una pantalla distinta, intenta regresar.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        /// <returns>
        /// <see langword="true"/> si al finalizar el navegador quedó en la pantalla de Consulta;
        /// <see langword="false"/> si la sesión expiró y por lo tanto el robot debe detenerse.
        /// </returns>
        Task<bool> IntentarRecuperarPantallaConsultaAsync(CancellationToken cancellationToken);
    }
}
