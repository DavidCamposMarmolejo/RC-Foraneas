using System.Threading;
using System.Threading.Tasks;

namespace SirabiRobot.Browser
{
    /// <summary>
    /// Contrato para la intercepción, mediante JavaScript inyectado, del Blob que SIRABI genera
    /// al construir el PDF del Acta Certificada (flujo interno: <c>xhr.responseType='blob'</c> →
    /// <c>new Blob(...)</c> → <c>URL.createObjectURL(blob)</c> → asignación a <c>iframePdf.src</c>).
    /// No se utiliza PrintScreen, OCR, reconocimiento de imágenes ni el botón de descarga nativo
    /// del navegador: el contenido se obtiene directamente en Base64 desde el propio Blob.
    /// </summary>
    public interface IPdfManager
    {
        /// <summary>
        /// Inyecta en la página actual el script que intercepta cualquier Blob generado
        /// posteriormente a través de <c>URL.createObjectURL</c>, sin alterar el comportamiento
        /// normal de SIRABI (la vista previa del PDF se sigue mostrando con normalidad).
        /// Debe invocarse ANTES de disparar la acción de SIRABI que genera el PDF (clic en
        /// "Acta Certificada PDF" / "Forma Valorada"), para no perder la ventana de captura.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task PrepararInterceptorDeBlobAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Espera a que el interceptor previamente inyectado capture un Blob, lo convierte de
        /// Base64 a binario y lo guarda en disco dentro de la carpeta configurada, con el
        /// nombre de archivo igual a la Cadena (por ejemplo <c>10100100012026000010.pdf</c>).
        /// </summary>
        /// <param name="cadena">Cadena de 19 caracteres, usada como nombre del archivo PDF.</param>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        /// <returns>Ruta completa del archivo PDF guardado en disco.</returns>
        Task<string> EsperarBlobYGuardarPdfAsync(string cadena, CancellationToken cancellationToken);
    }
}
