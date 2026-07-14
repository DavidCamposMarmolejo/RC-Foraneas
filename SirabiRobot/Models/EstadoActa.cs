namespace SirabiRobot.Models
{
    /// <summary>
    /// Representa los posibles estados de una fila de la tabla <c>ActasPendientes</c>.
    /// Los valores numéricos coinciden exactamente con la columna <c>Estado</c> (INT)
    /// definida en la base de datos, por lo que NUNCA deben reordenarse ni renumerarse.
    /// </summary>
    public enum EstadoActa
    {
        /// <summary>
        /// La solicitud fue registrada y todavía no ha sido tomada por el robot.
        /// </summary>
        Pendiente = 0,

        /// <summary>
        /// El robot tomó la solicitud y está ejecutando el flujo de automatización en SIRABI.
        /// </summary>
        Procesando = 1,

        /// <summary>
        /// El PDF del Acta Certificada fue descargado, convertido a Base64 y almacenado
        /// correctamente tanto en disco como en la columna <c>RutaPDF</c> (VARBINARY(MAX)).
        /// </summary>
        Descargado = 2,

        /// <summary>
        /// Ocurrió un error durante el procesamiento. El detalle se registra en la columna
        /// <c>Error</c> y el contador <c>Intentos</c> se incrementa.
        /// </summary>
        Error = 3,

        /// <summary>
        /// La búsqueda de la cadena en SIRABI no arrojó resultados.
        /// </summary>
        NoEncontrado = 4,

        /// <summary>
        /// El robot detectó que la sesión de SIRABI expiró o el navegador no está en la
        /// pantalla de Consulta. La solicitud permanece intacta hasta que el usuario
        /// vuelva a iniciar sesión manualmente.
        /// </summary>
        EsperandoSesion = 5
    }
}
