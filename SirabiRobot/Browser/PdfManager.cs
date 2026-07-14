using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SirabiRobot.Config;
using SirabiRobot.Helpers;

namespace SirabiRobot.Browser
{
    /// <summary>
    /// Implementación de <see cref="IPdfManager"/>. Inyecta un script que sobrescribe
    /// <c>URL.createObjectURL</c> para interceptar, sin alterar el comportamiento visual de
    /// SIRABI, cualquier Blob que la aplicación genere al construir el PDF del Acta
    /// Certificada. El Blob interceptado se lee con <c>FileReader.readAsDataURL</c> dentro del
    /// propio navegador y se expone como un objeto JSON (Base64, tipo MIME y tamaño) que .NET
    /// deserializa con Newtonsoft.Json antes de persistirlo en disco.
    /// </summary>
    public sealed class PdfManager : IPdfManager
    {
        private readonly IBrowserManager _navegador;
        private readonly SirabiOptions _opciones;
        private readonly ILogger<PdfManager> _logger;

        #region Scripts de intercepción inyectados en el navegador

        /// <summary>
        /// Sobrescribe <c>window.URL.createObjectURL</c> para capturar, mediante
        /// <c>FileReader</c>, cualquier Blob que SIRABI genere posteriormente, serializando su
        /// contenido y metadatos como JSON, sin interferir con la asignación normal de la URL
        /// resultante al <c>src</c> del iframe de vista previa. Es idempotente: si ya fue
        /// instalado en una ejecución previa, solo reinicia el estado.
        /// </summary>
        private const string ScriptPrepararInterceptor = """
            (function () {
                if (window.__sirabiInterceptorInstalado === true) {
                    window.__sirabiPdfCapturaJson = null;
                    window.__sirabiBlobCapturado = false;
                    return;
                }

                window.__sirabiInterceptorInstalado = true;
                window.__sirabiPdfCapturaJson = null;
                window.__sirabiBlobCapturado = false;

                var crearObjectURLOriginal = window.URL.createObjectURL.bind(window.URL);

                window.URL.createObjectURL = function (blob) {
                    try {
                        if (blob instanceof Blob) {
                            var lector = new FileReader();
                            lector.onload = function () {
                                window.__sirabiPdfCapturaJson = JSON.stringify({
                                    base64: lector.result,
                                    mimeType: blob.type,
                                    tamano: blob.size
                                });
                                window.__sirabiBlobCapturado = true;
                            };
                            lector.readAsDataURL(blob);
                        }
                    } catch (error) {
                        // Un fallo en la intercepción nunca debe romper el flujo normal de SIRABI.
                    }
                    return crearObjectURLOriginal(blob);
                };
            })();
            """;

        /// <summary>
        /// Devuelve <see langword="true"/> cuando el interceptor ya capturó y convirtió un Blob.
        /// </summary>
        private const string ScriptVerificarCapturado = "return window.__sirabiBlobCapturado === true;";

        /// <summary>
        /// Devuelve el JSON con el contenido Base64 y los metadatos del Blob capturado.
        /// </summary>
        private const string ScriptObtenerCapturaJson = "return window.__sirabiPdfCapturaJson;";

        /// <summary>
        /// Reinicia el estado de captura para dejar el interceptor listo para la siguiente acta.
        /// </summary>
        private const string ScriptReiniciarCaptura =
            "window.__sirabiPdfCapturaJson = null; window.__sirabiBlobCapturado = false;";

        #endregion

        /// <summary>
        /// Crea el manejador de PDF a partir del administrador del navegador, las opciones de
        /// configuración (ruta de descarga, timeouts) y el logger inyectado por el contenedor de DI.
        /// </summary>
        public PdfManager(IBrowserManager navegador, IOptions<SirabiOptions> opciones, ILogger<PdfManager> logger)
        {
            _navegador = navegador ?? throw new ArgumentNullException(nameof(navegador));
            _opciones = opciones?.Value ?? throw new ArgumentNullException(nameof(opciones));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc />
        public async Task PrepararInterceptorDeBlobAsync(CancellationToken cancellationToken)
        {
            await Task.Run(() =>
            {
                var ejecutorJs = (IJavaScriptExecutor)_navegador.ObtenerDriver();
                ejecutorJs.ExecuteScript(ScriptPrepararInterceptor);
            }, cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("Interceptor de Blob inyectado correctamente en la página de SIRABI.");
        }

        /// <inheritdoc />
        public async Task<string> EsperarBlobYGuardarPdfAsync(string cadena, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(cadena))
            {
                throw new ArgumentException("La Cadena no puede ser nula ni vacía.", nameof(cadena));
            }

            // La espera activa del Blob es síncrona (WebDriverWait); se ejecuta en un hilo de
            // fondo para no bloquear al llamador asíncrono.
            var captura = await Task.Run(() => EsperarYObtenerCaptura(cancellationToken), cancellationToken)
                .ConfigureAwait(false);

            var bytesPdf = ConvertirBase64ABytes(captura.Base64);

            // Paso 1: guardar primero en disco, exactamente como exige el requisito de negocio.
            var rutaCompleta = PathHelper.ObtenerRutaPdf(_opciones.RutaDescargaPdf, cadena);
            await File.WriteAllBytesAsync(rutaCompleta, bytesPdf, cancellationToken).ConfigureAwait(false);

            _logger.LogInformation(
                "PDF generado: {Ruta} ({Bytes} bytes, tipo {MimeType}) para la Cadena {Cadena}.",
                rutaCompleta, bytesPdf.Length, captura.MimeType, cadena);

            return rutaCompleta;
        }

        #region Métodos privados de apoyo

        /// <summary>
        /// Sondea, mediante <see cref="WebDriverWait"/>, hasta que el interceptor haya
        /// capturado un Blob, recupera y deserializa su JSON y reinicia el estado de captura.
        /// </summary>
        private CapturaBlobDto EsperarYObtenerCaptura(CancellationToken cancellationToken)
        {
            var driver = _navegador.ObtenerDriver();
            var ejecutorJs = (IJavaScriptExecutor)driver;

            var espera = new WebDriverWait(driver, TimeSpan.FromSeconds(_opciones.TimeoutSeleniumSegundos));
            espera.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

            try
            {
                espera.Until(_ =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    return ejecutorJs.ExecuteScript(ScriptVerificarCapturado) is bool capturado && capturado;
                });
            }
            catch (WebDriverTimeoutException excepcion)
            {
                throw new InvalidOperationException(
                    "No se detectó la generación del Blob del PDF del Acta Certificada dentro del tiempo esperado.",
                    excepcion);
            }

            var capturaJson = ejecutorJs.ExecuteScript(ScriptObtenerCapturaJson) as string;
            ejecutorJs.ExecuteScript(ScriptReiniciarCaptura);

            if (string.IsNullOrEmpty(capturaJson))
            {
                throw new InvalidOperationException("El Blob interceptado no contiene datos válidos.");
            }

            var captura = JsonConvert.DeserializeObject<CapturaBlobDto>(capturaJson);

            if (captura is null || string.IsNullOrEmpty(captura.Base64))
            {
                throw new InvalidOperationException("El JSON del Blob interceptado no contiene un Base64 válido.");
            }

            return captura;
        }

        /// <summary>
        /// Convierte el contenido capturado (que incluye el prefijo <c>data:mime;base64,</c>)
        /// a un arreglo de bytes listo para persistirse en disco y en la base de datos.
        /// </summary>
        private static byte[] ConvertirBase64ABytes(string contenidoDataUrl)
        {
            var indiceSeparador = contenidoDataUrl.IndexOf(',');
            var soloBase64 = indiceSeparador >= 0
                ? contenidoDataUrl[(indiceSeparador + 1)..]
                : contenidoDataUrl;

            return Convert.FromBase64String(soloBase64);
        }

        #endregion

        /// <summary>
        /// Representa el objeto JSON que el script de intercepción serializa en el navegador
        /// con <c>JSON.stringify</c>, deserializado en .NET mediante Newtonsoft.Json. Los
        /// nombres de propiedad coinciden, sin distinguir mayúsculas/minúsculas, con las claves
        /// generadas en JavaScript (<c>base64</c>, <c>mimeType</c>, <c>tamano</c>).
        /// </summary>
        private sealed class CapturaBlobDto
        {
            /// <summary>
            /// Contenido del Blob codificado como <c>data:mime;base64,...</c>.
            /// </summary>
            public string Base64 { get; set; } = string.Empty;

            /// <summary>
            /// Tipo MIME reportado por el propio Blob (por ejemplo <c>application/pdf</c>).
            /// </summary>
            public string MimeType { get; set; } = string.Empty;

            /// <summary>
            /// Tamaño en bytes reportado por el propio Blob, útil para fines de diagnóstico.
            /// </summary>
            public long Tamano { get; set; }
        }
    }
}
