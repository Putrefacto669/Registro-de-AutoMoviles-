namespace RegistroVehicular.Models
{
    /// <summary>
    /// Representa a un usuario que puede iniciar sesión en el sistema.
    /// </summary>
    public class Usuario : Persona
    {
        public string NombreUsuario { get; set; } = string.Empty;

        /// <summary>
        /// Se almacena únicamente el hash (SHA-256) de la contraseña, nunca en texto plano.
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;
        public RolUsuario Rol { get; set; } = RolUsuario.Operador;
        public bool Activo { get; set; } = true;

        public override string NombreCompleto()
        {
            return base.NombreCompleto() + $" [{Rol}]";
        }
    }
}
