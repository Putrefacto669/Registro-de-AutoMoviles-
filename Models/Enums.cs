namespace RegistroVehicular.Models
{
    /// <summary>
    /// Roles disponibles para los usuarios del sistema.
    /// </summary>
    public enum RolUsuario
    {
        Administrador = 1,
        Operador = 2
    }

    /// <summary>
    /// Estado actual de un vehículo dentro del registro.
    /// </summary>
    public enum EstadoVehiculo
    {
        Activo = 1,
        Suspendido = 2,
        Robado = 3,
        DeBaja = 4
    }

    /// <summary>
    /// Tipo/clase de vehículo registrado.
    /// </summary>
    public enum TipoVehiculo
    {
        Automovil = 1,
        Motocicleta = 2,
        Camioneta = 3,
        Camion = 4,
        Bus = 5
    }
}
