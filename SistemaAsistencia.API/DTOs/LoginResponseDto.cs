namespace SistemaAsistencia.API.DTOs
{
    public class LoginResponseDto
    {
        public bool EsExitoso { get; set; }
        public string Mensaje { get; set; }
        public string NombreCompleto { get; set; }
        public string Token { get; set; }
    }
}