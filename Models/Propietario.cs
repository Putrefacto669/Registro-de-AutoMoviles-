namespace RegistroVehicular.Models
{
    /// <summary>
    /// Representa al propietario de uno o varios vehículos.
    /// </summary>
    public class Propietario : Persona
    {
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public override string NombreCompleto()
        {
            return base.NombreCompleto() + " (Propietario)";
        }
    }
}
