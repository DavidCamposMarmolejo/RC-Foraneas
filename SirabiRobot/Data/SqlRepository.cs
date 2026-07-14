using System;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SirabiRobot.Config;
using SirabiRobot.Models;

namespace SirabiRobot.Data
{
    /// <summary>
    /// Implementación de <see cref="IActaRepository"/> basada en Dapper y
    /// <see cref="Microsoft.Data.SqlClient"/>. No utiliza Entity Framework: cada operación abre
    /// una conexión de corta duración (aprovechando el pool de conexiones de ADO.NET), ejecuta
    /// una única sentencia SQL y la cierra, lo que es adecuado para el bajo volumen y la
    /// naturaleza intermitente de las consultas de este robot.
    /// </summary>
    public sealed class SqlRepository : IActaRepository
    {
        private readonly SirabiOptions _opciones;
        private readonly ILogger<SqlRepository> _logger;

        /// <summary>
        /// Crea el repositorio a partir de las opciones de configuración (que incluyen la
        /// cadena de conexión) y el logger estructurado inyectado por el contenedor de DI.
        /// </summary>
        public SqlRepository(IOptions<SirabiOptions> opciones, ILogger<SqlRepository> logger)
        {
            _opciones = opciones.Value ?? throw new ArgumentNullException(nameof(opciones));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #region Lectura y toma de solicitudes

        /// <inheritdoc />
        public async Task<ActaPendiente?> ObtenerYMarcarProcesandoAsync(CancellationToken cancellationToken)
        {
            // Se usa una única sentencia UPDATE ... OUTPUT sobre un CTE con UPDLOCK/READPAST
            // para leer la solicitud pendiente más antigua y marcarla como "Procesando" de
            // forma atómica, evitando que dos ejecuciones concurrentes tomen la misma fila.
            const string sql = @"
                ;WITH SiguientePendiente AS (
                    SELECT TOP (1) *
                    FROM dbo.ActasPendientes WITH (ROWLOCK, READPAST, UPDLOCK)
                    WHERE Estado = @EstadoPendiente
                    ORDER BY FechaSolicitud ASC
                )
                UPDATE SiguientePendiente
                SET Estado = @EstadoProcesando
                OUTPUT inserted.Id,
                       inserted.Cadena,
                       inserted.Estado,
                       inserted.RutaPDF,
                       inserted.Error,
                       inserted.Intentos,
                       inserted.FechaSolicitud,
                       inserted.FechaProceso;";

            await using var conexion = new SqlConnection(_opciones.ConnectionString);
            await conexion.OpenAsync(cancellationToken);

            var comando = new CommandDefinition(
                sql,
                new { EstadoPendiente = (int)EstadoActa.Pendiente, EstadoProcesando = (int)EstadoActa.Procesando },
                cancellationToken: cancellationToken);

            var acta = await conexion.QueryFirstOrDefaultAsync<ActaPendiente>(comando);

            if (acta is not null)
            {
                _logger.LogInformation(
                    "SQL actualizado: Acta Id={Id} Cadena={Cadena} pasó de Pendiente a Procesando.",
                    acta.Id, acta.Cadena);
            }

            return acta;
        }

        #endregion

        #region Actualización de resultados

        /// <inheritdoc />
        public async Task MarcarDescargadoAsync(int id, byte[] contenidoPdf, CancellationToken cancellationToken)
        {
            if (contenidoPdf is null)
            {
                throw new ArgumentNullException(nameof(contenidoPdf));
            }

            const string sql = @"
                UPDATE dbo.ActasPendientes
                SET Estado = @EstadoDescargado,
                    RutaPDF = @ContenidoPdf,
                    FechaProceso = GETDATE()
                WHERE Id = @Id;";

            await using var conexion = new SqlConnection(_opciones.ConnectionString);
            await conexion.OpenAsync(cancellationToken);

            var comando = new CommandDefinition(
                sql,
                new { Id = id, ContenidoPdf = contenidoPdf, EstadoDescargado = (int)EstadoActa.Descargado },
                cancellationToken: cancellationToken);

            await conexion.ExecuteAsync(comando);

            _logger.LogInformation(
                "SQL actualizado: Acta Id={Id} marcada como Descargado ({Bytes} bytes de PDF).",
                id, contenidoPdf.Length);
        }

        /// <inheritdoc />
        public async Task MarcarErrorAsync(int id, string mensajeError, CancellationToken cancellationToken)
        {
            // La columna Error es VARCHAR(250): se trunca defensivamente para evitar que SQL
            // Server rechace la actualización si el mensaje de excepción es más largo.
            var mensajeTruncado = TruncarMensajeError(mensajeError);

            const string sql = @"
                UPDATE dbo.ActasPendientes
                SET Estado = @EstadoError,
                    Intentos = Intentos + 1,
                    Error = @Error
                WHERE Id = @Id;";

            await using var conexion = new SqlConnection(_opciones.ConnectionString);
            await conexion.OpenAsync(cancellationToken);

            var comando = new CommandDefinition(
                sql,
                new { Id = id, Error = mensajeTruncado, EstadoError = (int)EstadoActa.Error },
                cancellationToken: cancellationToken);

            await conexion.ExecuteAsync(comando);

            _logger.LogWarning(
                "SQL actualizado: Acta Id={Id} marcada como Error. Detalle: {Error}",
                id, mensajeTruncado);
        }

        /// <inheritdoc />
        public async Task MarcarNoEncontradoAsync(int id, CancellationToken cancellationToken)
        {
            const string sql = @"
                UPDATE dbo.ActasPendientes
                SET Estado = @EstadoNoEncontrado,
                    FechaProceso = GETDATE()
                WHERE Id = @Id;";

            await using var conexion = new SqlConnection(_opciones.ConnectionString);
            await conexion.OpenAsync(cancellationToken);

            var comando = new CommandDefinition(
                sql,
                new { Id = id, EstadoNoEncontrado = (int)EstadoActa.NoEncontrado },
                cancellationToken: cancellationToken);

            await conexion.ExecuteAsync(comando);

            _logger.LogWarning("SQL actualizado: Acta Id={Id} marcada como No Encontrado.", id);
        }

        /// <inheritdoc />
        public async Task MarcarEsperandoSesionAsync(int id, CancellationToken cancellationToken)
        {
            // No se toca FechaProceso: la solicitud no ha terminado, solo está en espera
            // de que el usuario restablezca la sesión para poder reintentarse.
            const string sql = @"
                UPDATE dbo.ActasPendientes
                SET Estado = @EstadoEsperandoSesion
                WHERE Id = @Id;";

            await using var conexion = new SqlConnection(_opciones.ConnectionString);
            await conexion.OpenAsync(cancellationToken);

            var comando = new CommandDefinition(
                sql,
                new { Id = id, EstadoEsperandoSesion = (int)EstadoActa.EsperandoSesion },
                cancellationToken: cancellationToken);

            await conexion.ExecuteAsync(comando);

            _logger.LogWarning("SQL actualizado: Acta Id={Id} regresó a Esperando Sesión.", id);
        }

        #endregion

        #region Consultas de apoyo para la interfaz

        /// <inheritdoc />
        public async Task<int> ContarPendientesAsync(CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM dbo.ActasPendientes
                WHERE Estado = @EstadoPendiente;";

            await using var conexion = new SqlConnection(_opciones.ConnectionString);
            await conexion.OpenAsync(cancellationToken);

            var comando = new CommandDefinition(
                sql,
                new { EstadoPendiente = (int)EstadoActa.Pendiente },
                cancellationToken: cancellationToken);

            return await conexion.ExecuteScalarAsync<int>(comando);
        }

        #endregion

        #region Métodos privados de apoyo

        /// <summary>
        /// Trunca el mensaje de error al máximo permitido por la columna <c>Error VARCHAR(250)</c>.
        /// </summary>
        private static string TruncarMensajeError(string mensajeError)
        {
            const int longitudMaxima = 250;

            if (string.IsNullOrEmpty(mensajeError))
            {
                return string.Empty;
            }

            return mensajeError.Length <= longitudMaxima
                ? mensajeError
                : mensajeError.Substring(0, longitudMaxima);
        }

        #endregion
    }
}
