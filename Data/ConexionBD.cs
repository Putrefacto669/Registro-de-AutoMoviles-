using Microsoft.Data.SqlClient;

namespace RegistroVehicular.Data
{
    /// <summary>
    /// Encapsula la creación de conexiones a SQL Server.
    /// Toda la capa de acceso a datos pasa por esta clase (principio de responsabilidad única).
    /// </summary>
    public class ConexionBD
    {
        private readonly string _cadenaConexion;

        public ConexionBD(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("RegistroVehicularDB")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'RegistroVehicularDB' en appsettings.json");
        }

        /// <summary>
        /// Devuelve una conexión nueva y abierta. El código que la use debe envolverla en 'using'.
        /// </summary>
        public SqlConnection ObtenerConexion()
        {
            var conexion = new SqlConnection(_cadenaConexion);
            conexion.Open();
            return conexion;
        }
    }
}
