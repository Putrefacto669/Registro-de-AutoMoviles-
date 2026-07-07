namespace RegistroVehicular.Data
{
    /// <summary>
    /// Contrato genérico que deben cumplir todos los repositorios (CRUD).
    /// Permite tratar VehiculoRepositorio, PropietarioRepositorio, etc. de forma polimórfica.
    /// </summary>
    public interface IRepositorio<T>
    {
        List<T> ObtenerTodos();
        T? ObtenerPorId(int id);
        int Agregar(T entidad);
        bool Actualizar(T entidad);
        bool Eliminar(int id);
    }
}
