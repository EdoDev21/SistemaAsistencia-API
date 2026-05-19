using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Repositories
{
    public interface IRepositorioCatalogos
    {
        Task<IEnumerable<DepartamentoDto>> ObtenerDepartamentosAsync();
    }
}