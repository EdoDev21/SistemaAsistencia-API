using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SistemaAsistencia.API.Services;

namespace SistemaAsistencia.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class CatalogosController : ControllerBase
    {
        private readonly ICatalogoService _catalogoService;

        public CatalogosController(ICatalogoService catalogoService) => _catalogoService = catalogoService;

        [HttpGet("departamentos")]
        public async Task<IActionResult> GetDepartamentos()
        {
            var datos = await _catalogoService.ListarDepartamentosAsync();
            return Ok(datos);
        }
    }
}