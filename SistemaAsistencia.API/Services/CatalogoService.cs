using SistemaAsistencia.API.Repositories;
using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Services
{
    public class CatalogoService : ICatalogoService
    {
        private readonly IRepositorioCatalogos _repositorio;
        public CatalogoService(IRepositorioCatalogos repositorio) => _repositorio = repositorio;

        public async Task<IEnumerable<DepartamentoDto>> ListarDepartamentosAsync()
        {
            return await _repositorio.ObtenerDepartamentosAsync();
        }
    }
}