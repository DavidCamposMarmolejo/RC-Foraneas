using System;
using System.Threading;
using System.Threading.Tasks;

namespace SirabiRobot.Services
{
    /// <summary>
    /// Contrato del orquestador principal del robot. Coordina, sobre la sesión de SIRABI que el
    /// usuario ya dejó abierta y autenticada, el ciclo de sondeo de la tabla
    /// <c>ActasPendientes</c>, el procesamiento de cada solicitud y el pulso de "keep alive",
    /// exponiendo su estado a la interfaz de usuario mediante el evento <see cref="EstadoCambiado"/>.
    /// </summary>
    public interface IRobotService
    {
        /// <summary>
        /// Se dispara cada vez que cambia algún aspecto relevante del estado del robot. El
        /// evento puede originarse en un hilo de fondo: los suscriptores de WinForms deben
        /// mercadear la actualización al hilo de UI (por ejemplo, mediante <c>Control.BeginInvoke</c>).
        /// </summary>
        event EventHandler<RobotStatus>? EstadoCambiado;

        /// <summary>
        /// Estado actual de la máquina de estados del robot.
        /// </summary>
        RobotState EstadoActual { get; }

        /// <summary>
        /// Inicia el robot: adjunta el navegador, espera a que el usuario complete manualmente
        /// el inicio de sesión y posicione la pantalla de Consulta, y arranca los ciclos de
        /// sondeo y de "keep alive". No realiza ninguna acción si el robot ya está en marcha.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task IniciarAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Pausa el procesamiento de nuevas solicitudes sin desconectar el navegador ni
        /// detener el pulso de "keep alive". No tiene efecto si el robot no está en marcha.
        /// </summary>
        void Pausar();

        /// <summary>
        /// Reanuda el procesamiento de solicitudes previamente pausado.
        /// </summary>
        void Reanudar();

        /// <summary>
        /// Detiene por completo los ciclos de sondeo y de "keep alive" del robot. El navegador
        /// nunca se cierra: la sesión de Edge permanece abierta para que el usuario pueda
        /// volver a presionar "Iniciar" cuando lo requiera.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task DetenerAsync(CancellationToken cancellationToken);
    }
}
