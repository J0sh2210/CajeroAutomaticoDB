using System.Data;
using Microsoft.Data.SqlClient;
using CajeroAPI.Models;
using CajeroAPI.DTO;
namespace CajeroAPI.Repository
{
    public class CuentaHabienteRepository
    {
        private readonly string connectionString;

        public CuentaHabienteRepository(IConfiguration config)
        {
            connectionString = config.GetConnectionString("CajeroDB");
        }

        public async Task<string> Insertar(CuentaHabienteCreateDTO dto)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_CuentaHabienteTripleInsertar", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PrimerNombre", dto.PrimerNombre);
            cmd.Parameters.AddWithValue("@SegundoNombre", (object?)dto.SegundoNombre ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PrimerApellido", dto.PrimerApellido);
            cmd.Parameters.AddWithValue("@SegundoApellido", (object?)dto.SegundoApellido ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DPI", dto.DPI);
            cmd.Parameters.AddWithValue("@Correo", (object?)dto.Correo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Telefono", dto.Telefono);
            cmd.Parameters.AddWithValue("@Direccion", dto.Direccion);

            try
            {
                await cmd.ExecuteNonQueryAsync();
                return "Insertado correctamente";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }

        public async Task<CuentaHabiente> Obtener(int id)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_CuentaHabienteLeer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdCuentahabiente", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new CuentaHabiente
                {
                    IdCuentaHabiente = Convert.ToInt32(reader["IdCuentaHabiente"]),
                    PrimerNombre = reader["PrimerNombre"].ToString(),
                    PrimerApellido = reader["PrimerApellido"].ToString(),
                    DPI = reader["DPI"].ToString(),
                    Correo = reader["Correo"]?.ToString(),
                    Estado = reader["Estado"].ToString()
                };
            }

            return null;
        }

        public async Task<string> Actualizar(CuentaHabienteUpdateDTO dto)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_CuentaHabienteActualizar", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdCuentaHabeinte", dto.IdCuentaHabiente);
            cmd.Parameters.AddWithValue("@Telefono", (object?)dto.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Correo", (object?)dto.Correo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Direccion", (object?)dto.Direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Estado", (object?)dto.Estado ?? DBNull.Value);

            try
            {
                await cmd.ExecuteNonQueryAsync();
                return "Actualizado correctamente";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }
    }
}
