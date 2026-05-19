using SistemaAsistencia.API.Repositories;
using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IRepositorioEmpleados _repositorio;

        public EmpleadoService(IRepositorioEmpleados repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<EmpleadoDto>> ListarEmpleadosAsync()
        {
            return await _repositorio.ObtenerTodosAsync();
        }

        public async Task<bool> RegistrarEmpleadoAsync(CrearEmpleadoDto empleado)
        {

            return await _repositorio.CrearAsync(empleado);
        }

        public async Task<bool> EliminarEmpleadoAsync(int id)
        {
            return await _repositorio.DarDeBajaAsync(id);
        }
    }
}