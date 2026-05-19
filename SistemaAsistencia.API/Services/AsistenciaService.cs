using SistemaAsistencia.API.Repositories;
using SistemaAsistencia.API.DTOs;

namespace SistemaAsistencia.API.Services
{
    public class AsistenciaService : IAsistenciaService
    {
        private readonly IRepositorioAsistencia _repositorio;

        public AsistenciaService(IRepositorioAsistencia repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<RespuestaAsistenciaDto> ProcesarAsistenciaAsync(string numeroEmpleado)
        {
            var reglas = await _repositorio.ObtenerReglasHorarioAsync(numeroEmpleado);
            if (reglas == null) return new RespuestaAsistenciaDto { EsExitoso = false, Mensaje = "Empleado no encontrado." };

            DateTime ahora = DateTime.Now;
            TimeSpan horaActual = ahora.TimeOfDay;
            TimeSpan horaLimite = reglas.HoraEntrada.Add(TimeSpan.FromMinutes(reglas.Tolerancia));

            string estado = "A_TIEMPO";
            int minutosRetardo = 0;

            if (horaActual > horaLimite)
            {
                estado = "RETARDO";
                minutosRetardo = (int)(horaActual - reglas.HoraEntrada).TotalMinutes;
            }

            bool guardado = await _repositorio.RegistrarEntradaAsync(numeroEmpleado, ahora);

            if (!guardado) return new RespuestaAsistenciaDto { EsExitoso = false, Mensaje = "Error al guardar registro." };

            return new RespuestaAsistenciaDto
            {
                EsExitoso = true,
                Estado = estado,
                MinutosRetardo = minutosRetardo,
                Mensaje = estado == "A_TIEMPO" ? "Entrada registrada a tiempo." : $"Retardo registrado: {minutosRetardo} minutos."
            };
        }

        public async Task<IEnumerable<ReporteAsistenciaDto>> GenerarReporteAsync(DateTime inicio, DateTime fin)
        {
            var historialBruto = await _repositorio.ObtenerHistorialAsync(inicio, fin);
            var reporte = new List<ReporteAsistenciaDto>();

            foreach (var registro in historialBruto)
            {
                TimeSpan horaLlegada = registro.FechaHora.TimeOfDay;
                TimeSpan horaLimite = registro.HoraEntrada.Add(TimeSpan.FromMinutes(registro.Tolerancia));

                string estado = "A_TIEMPO";
                int minutosRetardo = 0;

                if (horaLlegada > horaLimite)
                {
                    estado = "RETARDO";
                    minutosRetardo = (int)(horaLlegada - registro.HoraEntrada).TotalMinutes;
                }

                reporte.Add(new ReporteAsistenciaDto
                {
                    NumeroEmpleado = registro.NumeroEmpleado,
                    NombreCompleto = registro.NombreCompleto,
                    Departamento = registro.Departamento,
                    FechaHora = registro.FechaHora,
                    Estado = estado,
                    MinutosRetardo = minutosRetardo
                });
            }

            return reporte;
        }
    }
}