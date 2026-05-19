using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Data;

namespace SistemaAsistencia.API.Repositories
{
    public class RepositorioAuth : IRepositorioAuth
    {
        private readonly string _cadenaConexion;

        public RepositorioAuth(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("MySqlConnection");
        }

        public async Task<dynamic> ObtenerCredencialesAsync(string numeroEmpleado)
        {
            using (var conexion = new MySqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();

                string query = @"SELECT nombre_completo, password_hash, es_administrador FROM empleados WHERE numero_empleado = @numeroEmpleado AND activo = 1;";

                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@numeroEmpleado", numeroEmpleado);
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new
                            {
                                NombreCompleto = reader.GetString(reader.GetOrdinal("nombre_completo")),
                                PasswordHash = reader.IsDBNull(reader.GetOrdinal("password_hash")) ? "" : reader.GetString(reader.GetOrdinal("password_hash")),
                                EsAdministrador = reader.GetBoolean(reader.GetOrdinal("es_administrador"))
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}