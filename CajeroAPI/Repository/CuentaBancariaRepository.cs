using System.Data;
using Microsoft.Data.SqlClient;
using CajeroAPI.Models;
using CajeroAPI.DTO;
namespace CajeroAPI.Repository
{
    public class CuentaBancariaRepository
    {
        private readonly string connectionString;

        public CuentaBancariaRepository(IConfiguration config)
        {
            connectionString = config.GetConnectionString("CajeroDB");
        }

        public async Task<string> InsertarCuenta(CuentaBancariaDTO dto)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_CuentaBancariaInsertar", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@NumeroCuenta", dto.NumeroCuenta);
            cmd.Parameters.AddWithValue("@Idtipocuenta", dto.IdTipoCuenta);
            cmd.Parameters.AddWithValue("@Saldo", dto.Saldo);
            cmd.Parameters.AddWithValue("@IdCuentaHabiente", dto.IdCuentaHabiente);
            cmd.Parameters.AddWithValue("@IdUsuarioLogueado", dto.IdUsuarioLogueado);

            try
            {
                await cmd.ExecuteNonQueryAsync();
                return "Cuenta creada correctamente";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }

        public async Task<CuentaBancaria> ObtenerCuenta(int id)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_CuentaBancariaLeer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdCuentaBancaria", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new CuentaBancaria
                {
                    IdCuenta = Convert.ToInt32(reader["IdCuenta"]),
                    NumeroCuenta = reader["NumeroCuenta"].ToString(),
                    IdTipoCuenta = Convert.ToInt32(reader["IdTipoCuenta"]),
                    SaldoActual = Convert.ToDecimal(reader["SaldoActual"]),
                    FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                    Estado = reader["Estado"].ToString(),
                    IdCuentaHabiente = Convert.ToInt32(reader["IdCuentaHabiente"])
                };
            }

            return null;
        }

        public async Task<string> ActualizarCuenta(CuentaBancariaUpdateDTO dto)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_CuentaBancariaActualizar", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdCuentaBancaria", dto.IdCuentaBancaria);
            cmd.Parameters.AddWithValue("@Estado", dto.Estado);

            try
            {
                await cmd.ExecuteNonQueryAsync();
                return "Cuenta actualizada correctamente";
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }
    }
}
