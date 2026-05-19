using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using SistemaAsistencia.API.DTOs;
using System.Data;

namespace SistemaAsistencia.API.Repositories
{
    public class RepositorioCatalogos : IRepositorioCatalogos
    {
        private readonly string _cadenaConexion;
        public RepositorioCatalogos(IConfiguration config) => _cadenaConexion = config.GetConnectionString("MySqlConnection");

        public async Task<IEnumerable<DepartamentoDto>> ObtenerDepartamentosAsync()
        {
            var lista = new List<DepartamentoDto>();
            using var con = new MySqlConnection(_cadenaConexion);
            await con.OpenAsync();

            string query = "SELECT id, nombre FROM departamentos ORDER BY nombre ASC;";

            using var cmd = new MySqlCommand(query, con);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new DepartamentoDto
                {
                    Id = reader.GetInt32("id"),
                    Nombre = reader.GetString("nombre")
                });
            }
            return lista;
        }
    }
}