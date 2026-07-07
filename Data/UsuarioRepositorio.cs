using Microsoft.Data.SqlClient;
using RegistroVehicular.Models;

namespace RegistroVehicular.Data
{
    public class UsuarioRepositorio
    {
        private readonly ConexionBD _conexionBD;

        public UsuarioRepositorio(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        public Usuario? ObtenerPorNombreUsuario(string nombreUsuario)
        {
            const string sql = @"
                SELECT Id, Nombres, Apellidos, DPI, Telefono, Email, NombreUsuario, PasswordHash, Rol, Activo
                FROM Usuarios
                WHERE NombreUsuario = @NombreUsuario";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);

            using var lector = comando.ExecuteReader();
            if (!lector.Read()) return null;

            return new Usuario
            {
                Id = lector.GetInt32(lector.GetOrdinal("Id")),
                Nombres = lector.GetString(lector.GetOrdinal("Nombres")),
                Apellidos = lector.GetString(lector.GetOrdinal("Apellidos")),
                DPI = lector.GetString(lector.GetOrdinal("DPI")),
                Telefono = lector.GetString(lector.GetOrdinal("Telefono")),
                Email = lector.GetString(lector.GetOrdinal("Email")),
                NombreUsuario = lector.GetString(lector.GetOrdinal("NombreUsuario")),
                PasswordHash = lector.GetString(lector.GetOrdinal("PasswordHash")),
                Rol = (RolUsuario)lector.GetInt32(lector.GetOrdinal("Rol")),
                Activo = lector.GetBoolean(lector.GetOrdinal("Activo"))
            };
        }

        public int Agregar(Usuario u)
        {
            const string sql = @"
                INSERT INTO Usuarios (Nombres, Apellidos, DPI, Telefono, Email, NombreUsuario, PasswordHash, Rol, Activo)
                OUTPUT INSERTED.Id
                VALUES (@Nombres, @Apellidos, @DPI, @Telefono, @Email, @NombreUsuario, @PasswordHash, @Rol, @Activo)";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Nombres", u.Nombres);
            comando.Parameters.AddWithValue("@Apellidos", u.Apellidos);
            comando.Parameters.AddWithValue("@DPI", u.DPI);
            comando.Parameters.AddWithValue("@Telefono", u.Telefono);
            comando.Parameters.AddWithValue("@Email", u.Email);
            comando.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
            comando.Parameters.AddWithValue("@PasswordHash", u.PasswordHash);
            comando.Parameters.AddWithValue("@Rol", (int)u.Rol);
            comando.Parameters.AddWithValue("@Activo", u.Activo);

            return (int)comando.ExecuteScalar();
        }
    }
}
