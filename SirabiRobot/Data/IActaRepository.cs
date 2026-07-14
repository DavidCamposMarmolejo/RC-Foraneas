using System.Threading;
using System.Threading.Tasks;
using SirabiRobot.Models;

namespace SirabiRobot.Data
{
    /// <summary>
    /// Contrato de acceso a datos para la tabla <c>ActasPendientes</c>. Aísla al resto de la
    /// aplicación de los detalles de Dapper/SQL Server, permitiendo sustituir la implementación
    /// (por ejemplo en pruebas) sin afectar a <see cref="Services.RobotService"/>.
    /// </summary>
    public interface IActaRepository
    {
        /// <summary>
        /// Obtiene la solicitud pendiente más antigua (menor <c>FechaSolicitud</c>) y la marca
        /// atómicamente como <see cref="EstadoActa.Procesando"/> en la misma sentencia SQL,
        /// evitando así una condición de carrera entre la lectura y la actualización de estado.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        /// <returns>
        /// La solicitud tomada para procesar (ya con <c>Estado = 1</c> reflejado), o
        /// <see langword="null"/> si no existe ninguna solicitud pendiente en este momento.
        /// </returns>
        Task<ActaPendiente?> ObtenerYMarcarProcesandoAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Marca una solicitud como descargada exitosamente, persistiendo el contenido binario
        /// del PDF y la fecha de proceso.
        /// </summary>
        /// <param name="id">Identificador de la solicitud.</param>
        /// <param name="contenidoPdf">Contenido binario del PDF ya leído desde disco.</param>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task MarcarDescargadoAsync(int id, byte[] contenidoPdf, CancellationToken cancellationToken);

        /// <summary>
        /// Marca una solicitud como fallida, incrementa su contador de intentos y registra
        /// el mensaje de error. La solicitud nunca se elimina: permanece disponible para
        /// diagnóstico y eventual reintento manual.
        /// </summary>
        /// <param name="id">Identificador de la solicitud.</param>
        /// <param name="mensajeError">Descripción del error ocurrido (se trunca a 250 caracteres).</param>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task MarcarErrorAsync(int id, string mensajeError, CancellationToken cancellationToken);

        /// <summary>
        /// Marca una solicitud como "No Encontrado" cuando la búsqueda de la Cadena en SIRABI
        /// no arroja resultados.
        /// </summary>
        /// <param name="id">Identificador de la solicitud.</param>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task MarcarNoEncontradoAsync(int id, CancellationToken cancellationToken);

        /// <summary>
        /// Regresa una solicitud tomada en curso al estado "Esperando Sesión" cuando el robot
        /// detecta que la sesión de SIRABI expiró a mitad del procesamiento. La solicitud
        /// conserva su información y podrá reintentarse cuando el usuario vuelva a autenticarse.
        /// </summary>
        /// <param name="id">Identificador de la solicitud.</param>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task MarcarEsperandoSesionAsync(int id, CancellationToken cancellationToken);

        /// <summary>
        /// Cuenta cuántas solicitudes siguen en estado <see cref="EstadoActa.Pendiente"/>,
        /// utilizado por la interfaz para mostrar la cantidad de solicitudes en cola.
        /// </summary>
        /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
        Task<int> ContarPendientesAsync(CancellationToken cancellationToken);
    }
}
