using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Data;

namespace SistemaAsistencia.API.Repositories
{
    public class RepositorioAsistencia : IRepositorioAsistencia
    {
        private readonly string _cadenaConexion;

        public RepositorioAsistencia(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("MySqlConnection");
        }

        public async Task<bool> RegistrarEntradaAsync(string numeroEmpleado, DateTime fechaHora)
        {
            using (var conexion = new MySqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();

                string query = @"INSERT INTO asistencias (empleado_id, tipo_movimiento_id, fecha_hora) SELECT id, 1, @fechaHora FROM empleados WHERE numero_empleado = @numeroEmpleado AND activo = 1;";

                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@numeroEmpleado", numeroEmpleado);
                    comando.Parameters.AddWithValue("@fechaHora", fechaHora);

                    int filasAfectadas = await comando.ExecuteNonQueryAsync();

                    return filasAfectadas > 0;
                }
            }
        }

        public async Task<dynamic> ObtenerReglasHorarioAsync(string numeroEmpleado)
        {
            using (var conexion = new MySqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();
                string query = @"SELECT d.hora_entrada_oficial, d.minutos_tolerancia FROM empleados e JOIN departamentos d ON e.departamento_id = d.id WHERE e.numero_empleado = @numeroEmpleado AND e.activo = 1;";

                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@numeroEmpleado", numeroEmpleado);
                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new
                            {
                                HoraEntrada = reader.GetFieldValue<TimeSpan>(reader.GetOrdinal("hora_entrada_oficial")),
                                Tolerancia = Convert.ToInt32(reader["minutos_tolerancia"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public async Task<IEnumerable<dynamic>> ObtenerHistorialAsync(DateTime inicio, DateTime fin)
        {
            var lista = new List<dynamic>();
            using (var conexion = new MySqlConnection(_cadenaConexion))
            {
                await conexion.OpenAsync();

                string query = @"
            SELECT e.numero_empleado, e.nombre_completo, d.nombre AS departamento, a.fecha_hora, d.hora_entrada_oficial, d.minutos_tolerancia FROM asistencias a JOIN empleados e ON a.empleado_id = e.id JOIN departamentos d ON e.departamento_id = d.id WHERE a.fecha_hora >= @inicio AND a.fecha_hora <= @fin ORDER BY a.fecha_hora DESC;";

                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@inicio", inicio);
                    comando.Parameters.AddWithValue("@fin", fin.Date.AddDays(1).AddTicks(-1));

                    using (var reader = await comando.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new
                            {
                                NumeroEmpleado = reader.GetString("numero_empleado"),
                                NombreCompleto = reader.GetString("nombre_completo"),
                                Departamento = reader.GetString("departamento"),
                                FechaHora = reader.GetDateTime("fecha_hora"),
                                HoraEntrada = reader.GetFieldValue<TimeSpan>(reader.GetOrdinal("hora_entrada_oficial")),
                                Tolerancia = Convert.ToInt32(reader["minutos_tolerancia"])
                            });
                        }
                    }
                }
            }
            return lista;
        }
    }
}