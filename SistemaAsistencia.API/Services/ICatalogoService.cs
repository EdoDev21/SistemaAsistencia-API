using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Services
{
    public interface ICatalogoService
    {
        Task<IEnumerable<DepartamentoDto>> ListarDepartamentosAsync();
    }
}