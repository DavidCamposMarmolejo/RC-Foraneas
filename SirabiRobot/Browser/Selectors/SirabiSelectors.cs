using OpenQA.Selenium;

namespace SirabiRobot.Browser.Selectors
{
    /// <summary>
    /// Punto único de verdad para todos los localizadores (IDs, XPath, CSS) utilizados por
    /// Selenium sobre la interfaz web de SIRABI. Centralizar los selectores aquí evita
    /// "strings mágicos" duplicados en los distintos managers y facilita el mantenimiento
    /// cuando el DOM de SIRABI cambie: solo hay que tocar este archivo.
    /// </summary>
    /// <remarks>
    /// Regla de diseño exigida por el negocio: los elementos cuyo atributo <c>onclick</c>
    /// contiene parámetros dinámicos por acta (la cadena, el folio, etc.) NUNCA se localizan
    /// por el valor completo de ese atributo. En su lugar se localizan por su texto visible
    /// o por estructura estable del DOM.
    /// </remarks>
    internal static class SirabiSelectors
    {
        #region Pantalla de Consulta

        /// <summary>
        /// Campo de texto donde se captura la Cadena de 19 caracteres a buscar.
        /// </summary>
        public static By InputCadena { get; } = By.Id("cadena");

        /// <summary>
        /// Botón que ejecuta la búsqueda de la Cadena capturada.
        /// </summary>
        public static By BotonBuscarCadena { get; } = By.Id("cadenaForm-btn");

        #endregion

        #region Menú de opciones del resultado

        /// <summary>
        /// Botón "split" que despliega el menú de opciones (Certificación, etc.) del resultado
        /// de la búsqueda. Se localiza por su combinación estable de clases Bootstrap.
        /// </summary>
        public static By BotonMenuOpciones { get; } =
            By.CssSelector("button.btn.btn-secondary.dropdown-toggle.dropdown-toggle-split");

        /// <summary>
        /// Enlace "Certificación" del menú desplegado. Se localiza por su texto visible,
        /// nunca por el valor dinámico de su atributo <c>onclick</c> (que incluye la cadena
        /// y el tipo de acta como parámetros).
        /// </summary>
        public static By EnlaceCertificacion { get; } =
            By.XPath(".//a[contains(normalize-space(string(.)), 'Certificación')]");

        #endregion

        #region Modal de Folio

        /// <summary>
        /// Campo numérico del modal donde siempre debe capturarse el folio fijo "7".
        /// </summary>
        public static By InputFolio { get; } = By.Id("folio1");

        /// <summary>
        /// Botón "Aceptar" del modal de folio. Su atributo <c>onclick</c> invoca siempre
        /// <c>_getFoliosImpresionActa(1)</c> con el mismo parámetro fijo "1" (no varía por
        /// acta), por lo que es seguro usarlo como localizador estable adicional al texto.
        /// </summary>
        public static By BotonAceptarFolio { get; } =
            By.XPath(".//button[contains(@onclick, '_getFoliosImpresionActa') and " +
                      "contains(normalize-space(string(.)), 'Aceptar')]");

        /// <summary>
        /// Contenedor genérico de un modal Bootstrap visible en pantalla. Se usa tanto para
        /// esperar su aparición como para detectar modales huérfanos a cerrar en recuperación.
        /// </summary>
        public static By ModalVisible { get; } = By.CssSelector("div.modal.show, div.modal.in");

        /// <summary>
        /// Botón estándar de cierre ("X") de un modal Bootstrap.
        /// </summary>
        public static By BotonCerrarModal { get; } =
            By.CssSelector("div.modal.show button.close, div.modal.in button.close, " +
                            "div.modal.show [data-dismiss='modal'], div.modal.in [data-dismiss='modal']");

        #endregion

        #region Vista previa del Acta

        /// <summary>
        /// Botón que dispara la generación/descarga del PDF del Acta Certificada.
        /// </summary>
        public static By BotonDescargarPdfActa { get; } = By.Id("downloadPDFActa");

        /// <summary>
        /// Iframe donde SIRABI proyecta la vista previa del PDF una vez creado el Blob.
        /// </summary>
        public static By IframePreviewPdf { get; } = By.Id("iframePdf");

        #endregion

        #region Forma Valorada

        /// <summary>
        /// Enlace "Forma Valorada" del menú de impresión de folios. Se localiza por su texto
        /// visible; su atributo <c>onclick</c> incluye la serie y la cadena como parámetros
        /// dinámicos y por lo tanto nunca se usa como localizador.
        /// </summary>
        public static By EnlaceFormaValorada { get; } =
            By.XPath(".//a[contains(normalize-space(string(.)), 'Forma Valorada')]");

        #endregion

        #region Detección de sesión y navegación

        /// <summary>
        /// Fragmento de URL presente cuando SIRABI redirige a la pantalla de autenticación.
        /// Su presencia indica que la sesión expiró y el robot debe detenerse.
        /// </summary>
        public const string FragmentoUrlLogin = "login";

        /// <summary>
        /// Campo de contraseña propio del formulario de autenticación. Su presencia en el DOM,
        /// junto con la ausencia de <see cref="InputCadena"/>, confirma que la sesión expiró.
        /// </summary>
        public static By InputPassword { get; } = By.CssSelector("input[type='password']");

        #endregion
    }
}
