using System;

namespace SirabiRobot.Services
{
    /// <summary>
    /// Fotografía inmutable del estado actual del robot, reportada por
    /// <see cref="IRobotService"/> hacia la interfaz de usuario (WinForms) cada vez que algo
    /// relevante cambia. Al ser un objeto de solo lectura, puede pasarse con seguridad entre
    /// el hilo de fondo del robot y el hilo de UI sin riesgo de modificaciones concurrentes.
    /// </summary>
    public sealed class RobotStatus
    {
        /// <summary>
        /// Estado actual de la máquina de estados del robot.
        /// </summary>
        public required RobotState Estado { get; init; }

        /// <summary>
        /// Indica si Selenium sigue adjuntado a la instancia de Edge.
        /// </summary>
        public required bool NavegadorConectado { get; init; }

        /// <summary>
        /// Indica si la sesión de SIRABI se considera activa (no expirada).
        /// </summary>
        public required bool SesionActiva { get; init; }

        /// <summary>
        /// Cantidad de solicitudes que siguen en estado Pendiente en la base de datos.
        /// </summary>
        public required int SolicitudesPendientes { get; init; }

        /// <summary>
        /// Última Cadena que el robot terminó de procesar (exitosa o no).
        /// </summary>
        public string? UltimaCadenaProcesada { get; init; }

        /// <summary>
        /// Ruta completa del último PDF generado exitosamente.
        /// </summary>
        public string? UltimoPdfGenerado { get; init; }

        /// <summary>
        /// Mensaje descriptivo del último error ocurrido, si aplica.
        /// </summary>
        public string? UltimoError { get; init; }

        /// <summary>
        /// Marca de tiempo en la que se generó esta fotografía de estado.
        /// </summary>
        public required DateTime MarcaDeTiempo { get; init; }
    }
}
