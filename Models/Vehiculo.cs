namespace RegistroVehicular.Models
{
    /// <summary>
    /// Representa un vehículo registrado en el sistema de tránsito.
    /// </summary>
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Anio { get; set; }
        public string Color { get; set; } = string.Empty;
        public string NumeroChasis { get; set; } = string.Empty;
        public string NumeroMotor { get; set; } = string.Empty;
        public TipoVehiculo Tipo { get; set; } = TipoVehiculo.Automovil;
        public EstadoVehiculo Estado { get; set; } = EstadoVehiculo.Activo;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relación con Propietario
        public int PropietarioId { get; set; }

        /// <summary>
        /// Propiedad de navegación, se llena manualmente al hacer JOIN en el repositorio.
        /// </summary>
        public Propietario? Propietario { get; set; }

        /// <summary>
        /// Descripción corta usada en tablas y reportes.
        /// </summary>
        public string DescripcionCorta()
        {
            return $"{Marca} {Modelo} {Anio} - Placa {Placa}";
        }
    }
}
