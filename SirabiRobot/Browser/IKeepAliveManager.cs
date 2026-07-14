using System.Threading;
using System.Threading.Tasks;

namespace SirabiRobot.Browser
{
    /// <summary>
    /// Contrato para la generación periódica de actividad mínima sobre la sesión del navegador,
    /// con el único fin de evitar que SIRABI la expire por inactividad. No debe, bajo ninguna
    /// circunstancia, modificar la pantalla, realizar búsquedas ni refrescar la página.
    /// </summary>
    public interface IKeepAliveManager
    {
        /// <summary>
        /// Ejecuta un único pulso de actividad no invasivo sobre la página actual.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task EjecutarPulsoAsync(CancellationToken cancellationToken);
    }
}
