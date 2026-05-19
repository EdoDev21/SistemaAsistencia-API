using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Repositories
{
    public interface IRepositorioEmpleados
    {
        Task<IEnumerable<EmpleadoDto>> ObtenerTodosAsync();
        Task<bool> CrearAsync(CrearEmpleadoDto empleado);
        Task<bool> DarDeBajaAsync(int id);
    }
}