using SistemaAsistencia.API.Repositories;
using SistemaAsistencia.API.DTOs;
using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SistemaAsistencia.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepositorioAuth _repositorio;
        private readonly IConfiguration _configuracion;

        public AuthService(IRepositorioAuth repositorio, IConfiguration configuracion)
        {
            _repositorio = repositorio;
            _configuracion = configuracion;
        }

        public async Task<LoginResponseDto> AutenticarAdminAsync(LoginRequestDto request)
        {
            var credenciales = await _repositorio.ObtenerCredencialesAsync(request.NumeroEmpleado);

            if (credenciales == null)
            {
                return new LoginResponseDto { EsExitoso = false, Mensaje = "Credenciales incorrectas." };
            }

            if (!credenciales.EsAdministrador)
            {
                return new LoginResponseDto { EsExitoso = false, Mensaje = "Acceso denegado. No cuenta con privilegios de administrador." };
            }

            bool esContrasenaValida = BCrypt.Net.BCrypt.Verify(request.Password, credenciales.PasswordHash);

            if (!esContrasenaValida)
            {
                return new LoginResponseDto { EsExitoso = false, Mensaje = "Credenciales incorrectas." };
            }

            string tokenJwt = GenerarTokenJwt(request.NumeroEmpleado, credenciales.NombreCompleto);

            return new LoginResponseDto
            {
                EsExitoso = true,
                Mensaje = "Autenticación exitosa.",
                NombreCompleto = credenciales.NombreCompleto,
                Token = tokenJwt
            };
        }

        private string GenerarTokenJwt(string numeroEmpleado, string nombreCompleto)
        {
            var llaveSecreta = _configuracion["Jwt:Key"];
            var llaveBytes = Encoding.UTF8.GetBytes(llaveSecreta);
            var llaveSimetrica = new SymmetricSecurityKey(llaveBytes);
            var credencialesFirma = new SigningCredentials(llaveSimetrica, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, numeroEmpleado),
                new Claim(ClaimTypes.Name, nombreCompleto),
                new Claim(ClaimTypes.Role, "Administrador")
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                Issuer = _configuracion["Jwt:Issuer"],
                Audience = _configuracion["Jwt:Audience"],
                SigningCredentials = credencialesFirma
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenConfigurado = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(tokenConfigurado);
        }
    }
}