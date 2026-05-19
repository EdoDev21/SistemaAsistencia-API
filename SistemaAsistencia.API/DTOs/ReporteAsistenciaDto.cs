namespace SistemaAsistencia.API.DTOs
{
    public class ReporteAsistenciaDto
    {
        public string NumeroEmpleado { get; set; }
        public string NombreCompleto { get; set; }
        public string Departamento { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; }
        public int MinutosRetardo { get; set; }
    }
}