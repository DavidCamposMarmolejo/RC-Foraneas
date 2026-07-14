using System;

namespace SirabiRobot.Models
{
    /// <summary>
    /// Representa una fila de la tabla <c>ActasPendientes</c>. Es un objeto de transferencia
    /// (POCO) mapeado por Dapper mediante convención de nombres, por lo que los nombres de
    /// las propiedades deben coincidir exactamente con los nombres de las columnas de la tabla.
    /// </summary>
    public sealed class ActaPendiente
    {
        /// <summary>
        /// Identificador único autogenerado (IDENTITY, PRIMARY KEY).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Cadena de 19 caracteres capturada en el campo de búsqueda de SIRABI
        /// (por ejemplo: "10100100012026000010"). Es el dato de negocio principal
        /// utilizado tanto para la búsqueda en SIRABI como para el nombre del PDF generado.
        /// </summary>
        public string Cadena { get; set; } = string.Empty;

        /// <summary>
        /// Estado actual de la solicitud. Se persiste como INT en la base de datos
        /// y se expone fuertemente tipado mediante <see cref="EstadoActa"/> en la capa de negocio.
        /// </summary>
        public int Estado { get; set; }

        /// <summary>
        /// Contenido binario del PDF del Acta Certificada, una vez descargado. Es NULL
        /// mientras la solicitud no haya llegado al estado <see cref="EstadoActa.Descargado"/>.
        /// </summary>
        public byte[]? RutaPDF { get; set; }

        /// <summary>
        /// Mensaje descriptivo del último error ocurrido al procesar la solicitud, si aplica.
        /// </summary>
        public string? Error { get; set; }

        /// <summary>
        /// Número de intentos de procesamiento realizados hasta el momento.
        /// </summary>
        public int Intentos { get; set; }

        /// <summary>
        /// Fecha y hora en que la solicitud fue registrada por el sistema de origen.
        /// </summary>
        public DateTime FechaSolicitud { get; set; }

        /// <summary>
        /// Fecha y hora en que el robot finalizó el procesamiento (exitoso o con error).
        /// Es NULL mientras la solicitud siga pendiente o en curso.
        /// </summary>
        public DateTime? FechaProceso { get; set; }
    }
}
