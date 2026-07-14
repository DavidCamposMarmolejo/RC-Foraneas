using System.Threading;
using System.Threading.Tasks;

namespace SirabiRobot.Browser
{
    /// <summary>
    /// Contrato para el flujo de negocio de búsqueda y generación de la vista previa del Acta
    /// Certificada dentro de SIRABI: captura de la Cadena, selección de "Certificación",
    /// llenado del modal de folio, clic en "Acta Certificada PDF" y selección de
    /// "Forma Valorada". Toda la localización de elementos se realiza mediante IDs, XPath o
    /// CSS Selectors estables; nunca mediante coordenadas de pantalla ni reconocimiento visual.
    /// </summary>
    public interface ISearchManager
    {
        /// <summary>
        /// Ejecuta, sobre la pantalla de Consulta ya posicionada por el usuario, el flujo
        /// completo necesario para que SIRABI dispare internamente la generación del Blob del
        /// PDF del Acta Certificada correspondiente a <paramref name="cadena"/>.
        /// </summary>
        /// <param name="cadena">Cadena de 19 caracteres a buscar.</param>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        /// <returns>
        /// <see langword="true"/> si la búsqueda encontró resultados y el flujo se completó
        /// hasta disparar la generación del PDF; <see langword="false"/> si la Cadena no arrojó
        /// resultados en SIRABI.
        /// </returns>
        Task<bool> EjecutarFlujoDescargaActaAsync(string cadena, CancellationToken cancellationToken);
    }
}
