using System;
using System.IO;

namespace SirabiRobot.Helpers
{
    /// <summary>
    /// Utilidad estática para la resolución y creación segura de rutas de archivos utilizadas
    /// por el robot (carpeta de descarga de PDFs). Centraliza esta lógica para que ningún otro
    /// componente construya rutas de archivo "a mano" ni duplique la creación de directorios.
    /// </summary>
    public static class PathHelper
    {
        /// <summary>
        /// Garantiza que el directorio indicado exista, creándolo (incluyendo directorios
        /// intermedios) si aún no existe. La operación es idempotente: si el directorio ya
        /// existe, no realiza ninguna acción ni lanza excepción.
        /// </summary>
        /// <param name="ruta">Ruta absoluta del directorio a asegurar.</param>
        /// <returns>La misma <paramref name="ruta"/> recibida, para permitir encadenamiento.</returns>
        public static string AsegurarDirectorio(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
            {
                throw new ArgumentException("La ruta del directorio no puede ser nula ni vacía.", nameof(ruta));
            }

            Directory.CreateDirectory(ruta);
            return ruta;
        }

        /// <summary>
        /// Construye la ruta completa del archivo PDF de una Cadena determinada, dentro de la
        /// carpeta de descarga configurada, asegurando primero que dicha carpeta exista.
        /// </summary>
        /// <param name="rutaCarpetaDescarga">Carpeta base configurada para guardar los PDF.</param>
        /// <param name="cadena">Cadena de 19 caracteres que da nombre al archivo (sin extensión).</param>
        /// <returns>Ruta completa, por ejemplo <c>C:\SirabiRobot\PDF\10100100012026000010.pdf</c>.</returns>
        public static string ObtenerRutaPdf(string rutaCarpetaDescarga, string cadena)
        {
            if (string.IsNullOrWhiteSpace(cadena))
            {
                throw new ArgumentException("La Cadena no puede ser nula ni vacía.", nameof(cadena));
            }

            var carpeta = AsegurarDirectorio(rutaCarpetaDescarga);
            return Path.Combine(carpeta, $"{cadena}.pdf");
        }
    }
}
