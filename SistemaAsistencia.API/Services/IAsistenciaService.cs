using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Services
{
    public interface IAsistenciaService
    {
        Task<RespuestaAsistenciaDto> ProcesarAsistenciaAsync(string numeroEmpleado);
        Task<IEnumerable<ReporteAsistenciaDto>> GenerarReporteAsync(DateTime inicio, DateTime fin);
    }
}
