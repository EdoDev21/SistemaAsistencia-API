using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Services
{
    public interface IEmpleadoService
    {
        Task<IEnumerable<EmpleadoDto>> ListarEmpleadosAsync();
        Task<bool> RegistrarEmpleadoAsync(CrearEmpleadoDto empleado);
        Task<bool> EliminarEmpleadoAsync(int id);
    }
}