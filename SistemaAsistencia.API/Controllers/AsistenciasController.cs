using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SistemaAsistencia.API.DTOs;
using SistemaAsistencia.API.Repositories;
using SistemaAsistencia.API.Services;

namespace SistemaAsistencia.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class AsistenciasController : ControllerBase
    {
        private readonly IAsistenciaService _asistenciaService;

        public AsistenciasController(IAsistenciaService asistenciaService)
        {
            _asistenciaService = asistenciaService;
        }

        [AllowAnonymous]
        [HttpPost("registro")]
        public async Task<IActionResult> RegistrarEntrada([FromBody] RegistroAsistenciaDto dto)
        {
            var resultado = await _asistenciaService.ProcesarAsistenciaAsync(dto.NumeroEmpleado);

            if (resultado.EsExitoso) return Ok(resultado);
            return BadRequest(resultado);
        }

        [HttpGet("reporte")]
        public async Task<IActionResult> ObtenerReporte([FromQuery] DateTime inicio, [FromQuery] DateTime fin)
        {
            if (inicio > fin)
            {
                return BadRequest(new { mensaje = "La fecha de inicio no puede ser posterior a la fecha de fin." });
            }

            var reporte = await _asistenciaService.GenerarReporteAsync(inicio, fin);

            return Ok(reporte);
        }
    }
}