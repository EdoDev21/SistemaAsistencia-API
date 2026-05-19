namespace SistemaAsistencia.API.Repositories
{
    public interface IRepositorioAuth
    {
        Task<dynamic> ObtenerCredencialesAsync(string numeroEmpleado);
    }
}