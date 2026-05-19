namespace SistemaAsistencia.API.DTOs
{
    public class EmpleadoDto
    {
        public int Id { get; set; }
        public string NumeroEmpleado { get; set; }
        public string NombreCompleto { get; set; }
        public string DepartamentoNombre { get; set; }
        public bool EsAdministrador { get; set; }
    }
}