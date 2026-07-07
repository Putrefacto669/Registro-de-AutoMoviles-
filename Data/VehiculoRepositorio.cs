using Microsoft.Data.SqlClient;
using RegistroVehicular.Models;
using System.Data;

namespace RegistroVehicular.Data
{
    /// <summary>
    /// Acceso a datos para la tabla Vehiculos, usando ADO.NET puro (SqlConnection/SqlCommand).
    /// </summary>
    public class VehiculoRepositorio : IRepositorio<Vehiculo>
    {
        private readonly ConexionBD _conexionBD;

        public VehiculoRepositorio(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD;
        }

        public List<Vehiculo> ObtenerTodos()
        {
            var lista = new List<Vehiculo>();

            const string sql = @"
                SELECT v.Id, v.Placa, v.Marca, v.Modelo, v.Anio, v.Color, v.NumeroChasis,
                       v.NumeroMotor, v.Tipo, v.Estado, v.FechaRegistro, v.PropietarioId,
                       p.Nombres, p.Apellidos, p.DPI
                FROM Vehiculos v
                INNER JOIN Propietarios p ON p.Id = v.PropietarioId
                ORDER BY v.FechaRegistro DESC";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            using var lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(MapearVehiculo(lector));
            }

            return lista;
        }

        public Vehiculo? ObtenerPorId(int id)
        {
            const string sql = @"
                SELECT v.Id, v.Placa, v.Marca, v.Modelo, v.Anio, v.Color, v.NumeroChasis,
                       v.NumeroMotor, v.Tipo, v.Estado, v.FechaRegistro, v.PropietarioId,
                       p.Nombres, p.Apellidos, p.DPI
                FROM Vehiculos v
                INNER JOIN Propietarios p ON p.Id = v.PropietarioId
                WHERE v.Id = @Id";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);

            using var lector = comando.ExecuteReader();
            return lector.Read() ? MapearVehiculo(lector) : null;
        }

        public int Agregar(Vehiculo v)
        {
            const string sql = @"
                INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, Color, NumeroChasis, NumeroMotor, Tipo, Estado, FechaRegistro, PropietarioId)
                OUTPUT INSERTED.Id
                VALUES (@Placa, @Marca, @Modelo, @Anio, @Color, @NumeroChasis, @NumeroMotor, @Tipo, @Estado, @FechaRegistro, @PropietarioId)";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            AgregarParametros(comando, v);

            return (int)comando.ExecuteScalar();
        }

        public bool Actualizar(Vehiculo v)
        {
            const string sql = @"
                UPDATE Vehiculos SET
                    Placa = @Placa, Marca = @Marca, Modelo = @Modelo, Anio = @Anio,
                    Color = @Color, NumeroChasis = @NumeroChasis, NumeroMotor = @NumeroMotor,
                    Tipo = @Tipo, Estado = @Estado, PropietarioId = @PropietarioId
                WHERE Id = @Id";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            AgregarParametros(comando, v);
            comando.Parameters.AddWithValue("@Id", v.Id);

            return comando.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(int id)
        {
            const string sql = "DELETE FROM Vehiculos WHERE Id = @Id";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);

            return comando.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Búsqueda por placa, marca o nombre de propietario (usado en el listado con filtro).
        /// </summary>
        public List<Vehiculo> Buscar(string texto)
        {
            var lista = new List<Vehiculo>();
            const string sql = @"
                SELECT v.Id, v.Placa, v.Marca, v.Modelo, v.Anio, v.Color, v.NumeroChasis,
                       v.NumeroMotor, v.Tipo, v.Estado, v.FechaRegistro, v.PropietarioId,
                       p.Nombres, p.Apellidos, p.DPI
                FROM Vehiculos v
                INNER JOIN Propietarios p ON p.Id = v.PropietarioId
                WHERE v.Placa LIKE @Texto OR v.Marca LIKE @Texto
                      OR p.Nombres LIKE @Texto OR p.Apellidos LIKE @Texto
                ORDER BY v.FechaRegistro DESC";

            using var conexion = _conexionBD.ObtenerConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Texto", $"%{texto}%");

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(MapearVehiculo(lector));
            }

            return lista;
        }

        private static void AgregarParametros(SqlCommand comando, Vehiculo v)
        {
            comando.Parameters.AddWithValue("@Placa", v.Placa);
            comando.Parameters.AddWithValue("@Marca", v.Marca);
            comando.Parameters.AddWithValue("@Modelo", v.Modelo);
            comando.Parameters.AddWithValue("@Anio", v.Anio);
            comando.Parameters.AddWithValue("@Color", v.Color);
            comando.Parameters.AddWithValue("@NumeroChasis", v.NumeroChasis);
            comando.Parameters.AddWithValue("@NumeroMotor", v.NumeroMotor);
            comando.Parameters.AddWithValue("@Tipo", (int)v.Tipo);
            comando.Parameters.AddWithValue("@Estado", (int)v.Estado);
            comando.Parameters.AddWithValue("@PropietarioId", v.PropietarioId);
            if (comando.CommandText.Contains("INSERT"))
            {
                comando.Parameters.AddWithValue("@FechaRegistro", v.FechaRegistro == default ? DateTime.Now : v.FechaRegistro);
            }
        }

        private static Vehiculo MapearVehiculo(SqlDataReader lector)
        {
            return new Vehiculo
            {
                Id = lector.GetInt32(lector.GetOrdinal("Id")),
                Placa = lector.GetString(lector.GetOrdinal("Placa")),
                Marca = lector.GetString(lector.GetOrdinal("Marca")),
                Modelo = lector.GetString(lector.GetOrdinal("Modelo")),
                Anio = lector.GetInt32(lector.GetOrdinal("Anio")),
                Color = lector.GetString(lector.GetOrdinal("Color")),
                NumeroChasis = lector.GetString(lector.GetOrdinal("NumeroChasis")),
                NumeroMotor = lector.GetString(lector.GetOrdinal("NumeroMotor")),
                Tipo = (TipoVehiculo)lector.GetInt32(lector.GetOrdinal("Tipo")),
                Estado = (EstadoVehiculo)lector.GetInt32(lector.GetOrdinal("Estado")),
                FechaRegistro = lector.GetDateTime(lector.GetOrdinal("FechaRegistro")),
                PropietarioId = lector.GetInt32(lector.GetOrdinal("PropietarioId")),
                Propietario = new Propietario
                {
                    Id = lector.GetInt32(lector.GetOrdinal("PropietarioId")),
                    Nombres = lector.GetString(lector.GetOrdinal("Nombres")),
                    Apellidos = lector.GetString(lector.GetOrdinal("Apellidos")),
                    DPI = lector.GetString(lector.GetOrdinal("DPI"))
                }
            };
        }
    }
}
