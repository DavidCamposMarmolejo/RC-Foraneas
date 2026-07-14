namespace SirabiRobot.Config
{
    /// <summary>
    /// Opciones de configuración de SirabiRobot, enlazadas desde la sección
    /// <c>"SirabiRobot"</c> de <c>appsettings.json</c> mediante el patrón <c>IOptions&lt;T&gt;</c>.
    /// Centraliza todos los valores parametrizables para evitar "números/strings mágicos"
    /// dispersos por el código (principio de responsabilidad única aplicado a la configuración).
    /// </summary>
    public sealed class SirabiOptions
    {
        /// <summary>
        /// Nombre de la sección raíz dentro de <c>appsettings.json</c> que contiene estas opciones.
        /// </summary>
        public const string SectionName = "SirabiRobot";

        /// <summary>
        /// Cadena de conexión a SQL Server. Se asigna explícitamente desde la sección
        /// <c>ConnectionStrings:SirabiDb</c> durante el arranque, ya que .NET separa por
        /// convención las cadenas de conexión del resto de la configuración de la aplicación.
        /// </summary>
        public string ConnectionString { get; set; } = string.Empty;

        /// <summary>
        /// Carpeta local donde se guardan físicamente los PDF descargados antes de leerlos
        /// como <c>byte[]</c> para persistirlos en la base de datos. Valor por defecto:
        /// <c>C:\SirabiRobot\PDF</c>.
        /// </summary>
        public string RutaDescargaPdf { get; set; } = @"C:\SirabiRobot\PDF";

        /// <summary>
        /// Intervalo, en segundos, con el que el robot consulta la tabla <c>ActasPendientes</c>
        /// en busca de nuevas solicitudes. Valor de negocio requerido: 2 segundos.
        /// </summary>
        public int IntervaloPollingSegundos { get; set; } = 2;

        /// <summary>
        /// Intervalo, en minutos, con el que se ejecuta el pulso de "keep alive" sobre la
        /// sesión del navegador para evitar que expire. Valor de negocio requerido: 3 minutos.
        /// </summary>
        public int IntervaloKeepAliveMinutos { get; set; } = 3;

        /// <summary>
        /// Tiempo máximo, en segundos, que <see cref="OpenQA.Selenium.Support.UI.WebDriverWait"/>
        /// esperará por cada condición esperada (aparición de elementos, modales, etc.)
        /// antes de considerar que la operación falló.
        /// </summary>
        public int TimeoutSeleniumSegundos { get; set; } = 20;

        /// <summary>
        /// Número máximo de intentos que se permiten para una misma solicitud antes de
        /// dejar de reintentarla automáticamente en ciclos posteriores.
        /// </summary>
        public int MaxIntentos { get; set; } = 3;

        /// <summary>
        /// Dirección "host:puerto" del endpoint de depuración remota de Microsoft Edge
        /// (por ejemplo <c>localhost:9222</c>) al cual el robot se adjunta para reutilizar
        /// la sesión ya autenticada por el usuario. El robot nunca abre una instancia nueva
        /// de Edge ni intenta iniciar sesión.
        /// </summary>
        public string EdgeDebuggerAddress { get; set; } = "localhost:9222";

        /// <summary>
        /// Valor fijo de negocio que siempre debe capturarse en el campo "folio1" del modal
        /// de Certificación antes de presionar "Aceptar". Requerimiento funcional: siempre "7".
        /// </summary>
        public string FolioActaCertificada { get; set; } = "7";
    }
}
