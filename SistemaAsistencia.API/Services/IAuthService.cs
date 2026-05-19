using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> AutenticarAdminAsync(LoginRequestDto request);
    }
}