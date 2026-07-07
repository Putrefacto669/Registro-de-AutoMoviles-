namespace RegistroVehicular.Models
{
    /// <summary>
    /// Clase base abstracta que representa a una persona dentro del sistema.
    /// Propietario y Usuario heredan de esta clase (herencia + abstracción).
    /// </summary>
    public abstract class Persona
    {
        public int Id { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string DPI { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Nombre completo. Método virtual: las clases hijas pueden sobreescribirlo (polimorfismo).
        /// </summary>
        public virtual string NombreCompleto()
        {
            return $"{Nombres} {Apellidos}";
        }
    }
}
