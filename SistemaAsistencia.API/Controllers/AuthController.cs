using Microsoft.AspNetCore.Mvc;
using SistemaAsistencia.API.DTOs;
using SistemaAsistencia.API.Services;

namespace SistemaAsistencia.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var resultado = await _authService.AutenticarAdminAsync(dto);

            if (resultado.EsExitoso)
            {
                return Ok(resultado);
            }

            return Unauthorized(resultado);
        }
    }
}