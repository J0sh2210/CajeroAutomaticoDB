using System.Data;
using Microsoft.Data.SqlClient;
using CajeroAPI.Models;
using CajeroAPI.DTO;
namespace CajeroAPI.Repository
{
    public class BitacoraRepository
    {
        private readonly string connectionString;

        public BitacoraRepository(IConfiguration config)
        {
            connectionString = config.GetConnectionString("CajeroDB");
        }

        public async Task<List<BitacoraRespuestaDTO>> ObtenerBitacora(BitacoraDTO dto)
        {
            var lista = new List<BitacoraRespuestaDTO>();

            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_BitacoraTransaccionesLeer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            // int? parámetros
            cmd.Parameters.AddWithValue("@IdBitacoraTransaccion", dto.IdBitacoraTransaccion.HasValue ? dto.IdBitacoraTransaccion.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@IdCuenta", dto.IdCuenta.HasValue ? dto.IdCuenta.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@IdTarjeta", dto.IdTarjeta.HasValue ? dto.IdTarjeta.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@IdUsuarioSistema", dto.IdUsuarioSistema.HasValue ? dto.IdUsuarioSistema.Value : DBNull.Value);

            // string Resultado
            cmd.Parameters.AddWithValue("@Resultado",string.IsNullOrWhiteSpace(dto.Resultado) || dto.Resultado == "string" ? DBNull.Value : dto.Resultado.Trim());

            // Fechas
            DateTime fechaInicio, fechaFin;
            cmd.Parameters.AddWithValue("@FechaInicio", !string.IsNullOrWhiteSpace(dto.FechaInicio) && DateTime.TryParse(dto.FechaInicio, out fechaInicio) ? fechaInicio : DBNull.Value);
            cmd.Parameters.AddWithValue("@FechaFin",!string.IsNullOrWhiteSpace(dto.FechaFin) && DateTime.TryParse(dto.FechaFin, out fechaFin)? fechaFin : DBNull.Value);

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new BitacoraRespuestaDTO
                {
                    IdBitacora = (int)reader["IdBitacora"],
                    IdCuenta = reader["IdCuenta"] as int?,
                    IdTransaccion = reader["IdTransaccion"] as int?,
                    IdTipoTransaccion = (int)reader["IdTipoTransaccion"],
                    IdUsuarioSistema = reader["IdUsuarioSistema"] as int?,
                    Monto = (decimal)reader["Monto"],
                    FechaHora = (DateTime)reader["FechaHora"],
                    SaldoAnterior = (decimal)reader["SaldoAnterior"],
                    SaldoNuevo = (decimal)reader["SaldoNuevo"],
                    Resultado = reader["Resultado"]?.ToString(),
                    MensajeError = reader["MensajeError"]?.ToString(),
                    FechaCheque = reader["FechaCheque"] as DateTime?,
                    IdTarjeta = reader["IdTarjeta"] as int?
                });
            }

            return lista;
        }
    }
}
