namespace SistemaAsistencia.API.DTOs
{
    public class CrearEmpleadoDto
    {
        public string NumeroEmpleado { get; set; }
        public string NombreCompleto { get; set; }
        public int DepartamentoId { get; set; }
        public bool EsAdministrador { get; set; }
        public string Password { get; set; }
    }
}