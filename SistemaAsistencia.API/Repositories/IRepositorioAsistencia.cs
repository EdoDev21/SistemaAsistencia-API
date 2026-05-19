namespace SistemaAsistencia.API.Repositories
{
    public interface IRepositorioAsistencia
    {
        Task<bool> RegistrarEntradaAsync(string numeroEmpleado, DateTime fechaHora);
        Task<dynamic> ObtenerReglasHorarioAsync(string numeroEmpleado);
        Task<IEnumerable<dynamic>> ObtenerHistorialAsync(DateTime inicio, DateTime fin);
    }
}
