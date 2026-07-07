using Microsoft.Data.SqlClient;
using RegistroVehicular.Models;

namespace RegistroVehicular.Data
{
    public class PropietarioRepositorio : IRepositorio<Propietario>
    {
        private readonly ConexionBD _conexionBD;

        public PropietarioRepositorio(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        public List<Propietario> ObtenerTodos()
        {
            var lista = new List<Propietario>();
            const string sql = "SELECT Id, Nombres, Apellidos, DPI, Telefono, Email, Direccion, FechaRegistro FROM Propietarios ORDER BY Apellidos";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            using var lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(Mapear(lector));
            }
            return lista;
        }

        public Propietario? ObtenerPorId(int id)
        {
            const string sql = "SELECT Id, Nombres, Apellidos, DPI, Telefono, Email, Direccion, FechaRegistro FROM Propietarios WHERE Id = @Id";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);

            using var lector = comando.ExecuteReader();
            return lector.Read() ? Mapear(lector) : null;
        }

        public int Agregar(Propietario p)
        {
            const string sql = @"
                INSERT INTO Propietarios (Nombres, Apellidos, DPI, Telefono, Email, Direccion, FechaRegistro)
                OUTPUT INSERTED.Id
                VALUES (@Nombres, @Apellidos, @DPI, @Telefono, @Email, @Direccion, @FechaRegistro)";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Nombres", p.Nombres);
            comando.Parameters.AddWithValue("@Apellidos", p.Apellidos);
            comando.Parameters.AddWithValue("@DPI", p.DPI);
            comando.Parameters.AddWithValue("@Telefono", p.Telefono);
            comando.Parameters.AddWithValue("@Email", p.Email);
            comando.Parameters.AddWithValue("@Direccion", p.Direccion);
            comando.Parameters.AddWithValue("@FechaRegistro", DateTime.Now);

            return (int)comando.ExecuteScalar();
        }

        public bool Actualizar(Propietario p)
        {
            const string sql = @"
                UPDATE Propietarios SET
                    Nombres = @Nombres, Apellidos = @Apellidos, DPI = @DPI,
                    Telefono = @Telefono, Email = @Email, Direccion = @Direccion
                WHERE Id = @Id";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Nombres", p.Nombres);
            comando.Parameters.AddWithValue("@Apellidos", p.Apellidos);
            comando.Parameters.AddWithValue("@DPI", p.DPI);
            comando.Parameters.AddWithValue("@Telefono", p.Telefono);
            comando.Parameters.AddWithValue("@Email", p.Email);
            comando.Parameters.AddWithValue("@Direccion", p.Direccion);
            comando.Parameters.AddWithValue("@Id", p.Id);

            return comando.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            const string sql = "DELETE FROM Propietarios WHERE Id = @Id";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);

            return comando.ExecuteNonQuery() > 0;
        }

        private static Propietario Mapear(SqlDataReader lector)
        {
            return new Propietario
            {
                Id = lector.GetInt32(lector.GetOrdinal("Id")),
                Nombres = lector.GetString(lector.GetOrdinal("Nombres")),
                Apellidos = lector.GetString(lector.GetOrdinal("Apellidos")),
                DPI = lector.GetString(lector.GetOrdinal("DPI")),
                Telefono = lector.GetString(lector.GetOrdinal("Telefono")),
                Email = lector.GetString(lector.GetOrdinal("Email")),
                Direccion = lector.GetString(lector.GetOrdinal("Direccion")),
                FechaRegistro = lector.GetDateTime(lector.GetOrdinal("FechaRegistro"))
            };
        }
    }
}
