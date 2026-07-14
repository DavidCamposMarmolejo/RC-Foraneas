namespace SirabiRobot.Services
{
    /// <summary>
    /// Representa el estado interno de la máquina de estados del robot (distinto del estado de
    /// cada solicitud individual, representado por <see cref="Models.EstadoActa"/>). Gobierna
    /// qué hilos de fondo están activos y qué acciones están permitidas en la interfaz.
    /// </summary>
    public enum RobotState
    {
        /// <summary>
        /// El robot no ha sido iniciado, o fue detenido explícitamente por el usuario (Salir).
        /// Ningún ciclo de polling ni de keep-alive está en ejecución.
        /// </summary>
        Detenido,

        /// <summary>
        /// El robot fue iniciado y está esperando, sin tocar ningún campo de autenticación, a
        /// que el usuario inicie sesión manualmente, resuelva el CAPTCHA y deje SIRABI
        /// posicionado en la pantalla de Consulta.
        /// </summary>
        EsperandoSesionInicial,

        /// <summary>
        /// El robot está operativo: consulta periódicamente la tabla <c>ActasPendientes</c> y
        /// ejecuta el pulso de "keep alive" sobre la sesión del navegador.
        /// </summary>
        Escuchando,

        /// <summary>
        /// El robot está ejecutando el flujo completo de descarga de un Acta Certificada.
        /// </summary>
        Procesando,

        /// <summary>
        /// El usuario pausó manualmente el robot: los ciclos de polling y procesamiento se
        /// detienen, pero la conexión con el navegador se conserva.
        /// </summary>
        Pausado,

        /// <summary>
        /// El robot detectó que la sesión de SIRABI expiró y se detuvo automáticamente,
        /// esperando que el usuario vuelva a iniciar sesión manualmente para poder reanudarse.
        /// </summary>
        EsperandoSesion
    }
}
