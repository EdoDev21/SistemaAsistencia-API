using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using SistemaAsistencia.API.DTOs;
using System.Data;

namespace SistemaAsistencia.API.Repositories
{
    public class RepositorioEmpleados : IRepositorioEmpleados
    {
        private readonly string _cadenaConexion;
        public RepositorioEmpleados(IConfiguration config) => _cadenaConexion = config.GetConnectionString("MySqlConnection");

        public async Task<IEnumerable<EmpleadoDto>> ObtenerTodosAsync()
        {
            var lista = new List<EmpleadoDto>();
            using var con = new MySqlConnection(_cadenaConexion);
            await con.OpenAsync();

            string query = @"
                SELECT e.id, e.numero_empleado, e.nombre_completo, d.nombre as departamento_nombre, e.es_administrador FROM empleados e JOIN departamentos d ON e.departamento_id = d.id WHERE e.activo = 1;";

            using var cmd = new MySqlCommand(query, con);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new EmpleadoDto
                {
                    Id = reader.GetInt32("id"),
                    NumeroEmpleado = reader.GetString("numero_empleado"),
                    NombreCompleto = reader.GetString("nombre_completo"),
                    DepartamentoNombre = reader.GetString("departamento_nombre"),
                    EsAdministrador = reader.GetBoolean("es_administrador")
                });
            }
            return lista;
        }

        public async Task<bool> CrearAsync(CrearEmpleadoDto empleado)
        {
            using var con = new MySqlConnection(_cadenaConexion);
            await con.OpenAsync();
            string query = @"INSERT INTO empleados (numero_empleado, nombre_completo, departamento_id, es_administrador, password_hash) VALUES (@num, @nom, @dep, @adm, @pass);";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@num", empleado.NumeroEmpleado);
            cmd.Parameters.AddWithValue("@nom", empleado.NombreCompleto);
            cmd.Parameters.AddWithValue("@dep", empleado.DepartamentoId);
            cmd.Parameters.AddWithValue("@adm", empleado.EsAdministrador);
            cmd.Parameters.AddWithValue("@pass", empleado.Password);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DarDeBajaAsync(int id)
        {
            using var con = new MySqlConnection(_cadenaConexion);
            await con.OpenAsync();
            string query = "UPDATE empleados SET activo = 0 WHERE id = @id;";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}