using RegistroVehicular.Data;
using RegistroVehicular.Models;
using System.Security.Cryptography;
using System.Text;

namespace RegistroVehicular.Services
{
    /// <summary>
    /// Lógica de negocio para login y manejo de contraseñas.
    /// </summary>
    public class AutenticacionService
    {
        private readonly UsuarioRepositorio _usuarioRepositorio;

        public AutenticacionService(UsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        /// <summary>
        /// Valida usuario y contraseña. Devuelve el Usuario si es correcto, null si no.
        /// </summary>
        public Usuario? ValidarCredenciales(string nombreUsuario, string password)
        {
            var usuario = _usuarioRepositorio.ObtenerPorNombreUsuario(nombreUsuario);
            if (usuario is null || !usuario.Activo) return null;

            var hashIngresado = CalcularHash(password);
            return hashIngresado == usuario.PasswordHash ? usuario : null;
        }

        public static string CalcularHash(string textoPlano)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(textoPlano));
            return Convert.ToHexString(bytes);
        }
    }
}
