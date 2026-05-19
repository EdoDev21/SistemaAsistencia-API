using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SistemaAsistencia.API.DTOs;
using SistemaAsistencia.API.Services;
using System.Security.Claims;
using System;
using System.Threading.Tasks;

namespace SistemaAsistencia.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class EmpleadosController : ControllerBase
    {
        private readonly IEmpleadoService _empleadoService;

        public EmpleadosController(IEmpleadoService empleadoService)
        {
            _empleadoService = empleadoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var empleados = await _empleadoService.ListarEmpleadosAsync();
            return Ok(empleados);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CrearEmpleadoDto dto)
        {
            var exito = await _empleadoService.RegistrarEmpleadoAsync(dto);
            if (exito) return Ok(new { mensaje = "Empleado creado correctamente." });
            return BadRequest(new { mensaje = "No se pudo crear el empleado." });
        }

        [HttpPut("{id}/baja")]
        public async Task<IActionResult> Delete(int id)
        {
            var adminIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                            ?? User.FindFirst("id")?.Value;

            if (int.TryParse(adminIdClaim, out int adminIdConectado))
            {
                if (adminIdConectado == id)
                {
                    throw new Exception("Medida de seguridad: No tienes permitido dar de baja tu propio usuario.");
                }
            }

            var exito = await _empleadoService.EliminarEmpleadoAsync(id);
            if (exito) return Ok(new { mensaje = "Empleado dado de baja." });
            return NotFound(new { mensaje = "Empleado no encontrado." });
        }
    }
}