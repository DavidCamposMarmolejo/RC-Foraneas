using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using SirabiRobot.Browser;
using SirabiRobot.Config;
using SirabiRobot.Data;
using SirabiRobot.Helpers;
using SirabiRobot.Services;

namespace SirabiRobot
{
    /// <summary>
    /// Punto de entrada de la aplicación. Configura Serilog, construye el host genérico con
    /// inyección de dependencias (registrando cada manager de navegador, el repositorio de
    /// datos y el orquestador del robot como servicios singleton, ya que todos comparten una
    /// única sesión de Edge que permanece abierta durante días) y arranca el formulario
    /// principal de WinForms.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Método principal de la aplicación. Se ejecuta en un hilo STA, requisito de WinForms
        /// y de Selenium al interactuar con componentes COM del sistema operativo.
        /// </summary>
        [STAThread]
        private static void Main(string[] args)
        {
            // Se crea un logger "de arranque" antes de construir el host, de modo que
            // cualquier excepción ocurrida durante la configuración inicial también quede
            // registrada en el archivo de log.
            Log.Logger = CrearConfiguracionDeSerilog().CreateLogger();

            try
            {
                using IHost host = ConstruirHost(args);

                // Se garantiza que la carpeta de descarga de PDFs exista antes de iniciar la
                // interfaz, para que el primer intento de guardar un Acta no falle por su ausencia.
                var opciones = host.Services.GetRequiredService<
                    Microsoft.Extensions.Options.IOptions<SirabiOptions>>().Value;
                PathHelper.AsegurarDirectorio(opciones.RutaDescargaPdf);

                ConfigurarAparienciaDeWinForms();

                var formularioPrincipal = host.Services.GetRequiredService<FrmPrincipal>();
                Application.Run(formularioPrincipal);
            }
            catch (Exception excepcion)
            {
                // Última línea de defensa: cualquier excepción no controlada en el arranque o
                // en el ciclo de vida de la aplicación se registra antes de finalizar el proceso.
                Log.Fatal(excepcion, "SirabiRobot finalizó de forma inesperada.");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        #region Configuración de Serilog

        /// <summary>
        /// Construye la configuración de Serilog: un único sink de archivo con rotación diaria,
        /// generando <c>Logs\Robot-yyyyMMdd.log</c>, tal como exige el requisito de negocio.
        /// </summary>
        private static LoggerConfiguration CrearConfiguracionDeSerilog()
        {
            var rutaBaseLogs = Path.Combine(AppContext.BaseDirectory, "Logs", "Robot-.log");

            const string plantillaDeSalida =
                "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}";

            return new LoggerConfiguration()
                .MinimumLevel.Information()
                .Enrich.FromLogContext()
                .WriteTo.File(
                    path: rutaBaseLogs,
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: plantillaDeSalida,
                    retainedFileCountLimit: 30,
                    shared: true);
        }

        #endregion

        #region Construcción del host genérico y del contenedor de dependencias

        /// <summary>
        /// Construye el host genérico de .NET, cargando <c>appsettings.json</c> (incluido de
        /// forma automática por <see cref="Host.CreateApplicationBuilder(string[])"/>),
        /// registrando Serilog como único proveedor de logging y dando de alta todos los
        /// servicios de la aplicación mediante inyección de dependencias.
        /// </summary>
        private static IHost ConstruirHost(string[] args)
        {
            var constructor = Host.CreateApplicationBuilder(args);

            // Serilog reemplaza por completo a los proveedores de logging por defecto.
            constructor.Logging.ClearProviders();
            constructor.Logging.AddSerilog(dispose: true);

            RegistrarOpciones(constructor);
            RegistrarServicios(constructor);

            return constructor.Build();
        }

        /// <summary>
        /// Enlaza <see cref="SirabiOptions"/> a la sección <c>"SirabiRobot"</c> de la
        /// configuración y completa la cadena de conexión desde <c>ConnectionStrings:SirabiDb</c>,
        /// ya que .NET separa por convención las cadenas de conexión del resto de la configuración.
        /// </summary>
        private static void RegistrarOpciones(HostApplicationBuilder constructor)
        {
            constructor.Services
                .Configure<SirabiOptions>(constructor.Configuration.GetSection(SirabiOptions.SectionName));

            constructor.Services.PostConfigure<SirabiOptions>(opciones =>
            {
                opciones.ConnectionString = constructor.Configuration.GetConnectionString("SirabiDb")
                    ?? throw new InvalidOperationException(
                        "No se encontró la cadena de conexión 'SirabiDb' en la configuración.");
            });
        }

        /// <summary>
        /// Registra, con ciclo de vida singleton, todos los managers de navegador, el
        /// repositorio de datos, el orquestador del robot y el formulario principal. El ciclo
        /// de vida singleton es intencional: toda la aplicación opera sobre una única sesión de
        /// Edge que el usuario mantiene abierta durante días.
        /// </summary>
        private static void RegistrarServicios(HostApplicationBuilder constructor)
        {
            constructor.Services.AddSingleton<IBrowserManager, BrowserManager>();
            constructor.Services.AddSingleton<ISessionManager, SessionManager>();
            constructor.Services.AddSingleton<ISearchManager, SearchManager>();
            constructor.Services.AddSingleton<IPdfManager, PdfManager>();
            constructor.Services.AddSingleton<IKeepAliveManager, KeepAliveManager>();
            constructor.Services.AddSingleton<IActaRepository, SqlRepository>();
            constructor.Services.AddSingleton<IRobotService, RobotService>();
            constructor.Services.AddSingleton<FrmPrincipal>();
        }

        #endregion

        #region Configuración visual de WinForms

        /// <summary>
        /// Aplica la configuración visual estándar de una aplicación WinForms moderna
        /// (equivalente explícito al método generado automáticamente por la plantilla),
        /// manteniendo el código totalmente visible y comentado.
        /// </summary>
        private static void ConfigurarAparienciaDeWinForms()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }

        #endregion
    }
}
