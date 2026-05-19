namespace SistemaAsistencia.API.DTOs
{
    public class RespuestaAsistenciaDto
    {
        public bool EsExitoso { get; set; }
        public string Mensaje { get; set; }
        public string Estado { get; set; }
        public int MinutosRetardo { get; set; }
    }
}
