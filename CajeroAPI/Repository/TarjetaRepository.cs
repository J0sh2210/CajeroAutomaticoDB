using System.Data;
using Microsoft.Data.SqlClient;
using CajeroAPI.Models;
using CajeroAPI.DTO;
namespace CajeroAPI.Repository
{
    public class TarjetaRepository
    {
        private readonly string connectionString;

        public TarjetaRepository(IConfiguration config)
        {
            connectionString = config.GetConnectionString("CajeroDB");
        }

        public async Task<string> Insertar(TarjetaDTO dto)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_TarjetaDebitoInsertar", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@NumeroTarjeta", dto.NumeroTarjeta);
            cmd.Parameters.AddWithValue("@CVV", dto.CVV);
            cmd.Parameters.AddWithValue("@FechaVencimiento", dto.FechaVencimiento);
            cmd.Parameters.AddWithValue("@IdCuenta", dto.IdCuenta);

            try
            {
                await cmd.ExecuteNonQueryAsync();
                return "Tarjeta creada";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }

        public async Task<TarjetaDebito> Obtener(int id)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_TarjetaDebitoleer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdTarjeta", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new TarjetaDebito
                {
                    IdTarjeta = Convert.ToInt32(reader["IdTarjeta"]),
                    NumeroTarjeta = reader["NumeroTarjeta"].ToString(),
                    CVV = reader["CVV"].ToString(),
                    FechaVencimiento = Convert.ToDateTime(reader["FechaVencimiento"]),
                    Estado = reader["Estado"].ToString(),
                    IdCuenta = Convert.ToInt32(reader["IdCuenta"])
                };
            }

            return null;
        }

        public async Task<string> Actualizar(TarjetaUpdateDTO dto)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_TarjetaDebitoActualizar", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdTarjeta", dto.IdTarjeta);
            cmd.Parameters.AddWithValue("@Estado", dto.Estado);
            cmd.Parameters.AddWithValue("@IdUsuarioLogueado", dto.IdUsuarioLogueado);

            try
            {
                await cmd.ExecuteNonQueryAsync();
                return "Tarjeta actualizada";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }
    }
}
