using System.Data;
using Microsoft.Data.SqlClient;
using CajeroAPI.Models;
namespace CajeroAPI.Repository
{
    public class TransaccionRepository
    {
        private readonly string connectionString;

        public TransaccionRepository(IConfiguration config)
        {
            connectionString = config.GetConnectionString("CajeroDB");
        }

        // Se llama al SP para que pueda procesar el Cheque
        public async Task<(string mensaje, bool exito)> ProcesarCheque(int idCuenta, int idUsuario, decimal monto, DateTime fechaCheque)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_Cheque", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdCuenta", idCuenta);
            cmd.Parameters.AddWithValue("@IdUsuarioSistema", idUsuario);
            cmd.Parameters.AddWithValue("@Monto", monto);
            cmd.Parameters.AddWithValue("@FechaCheque", fechaCheque);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                string mensaje = reader["Mensaje"].ToString();
                bool exito = Convert.ToInt32(reader["Exito"]) == 1;

                return (mensaje, exito);
            }

            return ("Error inesperado", false);
        }

        // Se llama al SP para que pueda procesar el deposito
        public async Task<(string mensaje, bool exito)> ProcesarDeposito(int idCuenta, int idUsuario, decimal monto)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_Deposito", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdCuenta", idCuenta);
            cmd.Parameters.AddWithValue("@IdUsuarioSistema", idUsuario);
            cmd.Parameters.AddWithValue("@Monto", monto);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                string mensaje = reader["Mensaje"].ToString();
                bool exito = Convert.ToInt32(reader["Exito"]) == 1;

                return (mensaje, exito);
            }

            return ("Error inesperado", false);
        }
        
        // Se llama al SP para que pueda procesar la Nota de Credito 
        public async Task<(string mensaje, bool exito)> ProcesarNotaCredito(int idCuenta, int idUsuario, decimal monto)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_NotaDeCredito", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdCuenta", idCuenta);
            cmd.Parameters.AddWithValue("@IdUsuarioSistema", idUsuario);
            cmd.Parameters.AddWithValue("@Monto", monto);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                string mensaje = reader["Mensaje"].ToString();
                bool exito = Convert.ToInt32(reader["Exito"]) == 1;

                return (mensaje, exito);
            }

            return ("Error inesperado", false);
        }

        //Se llama al SP para que pueda procesar la Nota de Debito
        public async Task<(string mensaje, bool exito)> ProcesarNotaDebito(int idCuenta, int idUsuario, decimal monto, int idTarjeta)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_NotaDeDebito", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdCuenta", idCuenta);
            cmd.Parameters.AddWithValue("@IdUsuarioSistema", idUsuario);
            cmd.Parameters.AddWithValue("@Monto", monto);
            cmd.Parameters.AddWithValue("@IdTarjeta", idTarjeta);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                string mensaje = reader["Mensaje"].ToString();
                bool exito = Convert.ToInt32(reader["Exito"]) == 1;

                return (mensaje, exito);
            }

            return ("Error inesperado", false);
        }

        //Se llama al SP para que pueda procesar el retiro
        public async Task<(string mensaje, bool exito)> ProcesarRetiro(int idCuenta, int idUsuario, decimal monto, int idTarjeta)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_Retiro", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdCuenta", idCuenta);
            cmd.Parameters.AddWithValue("@IdUsuarioSistema", idUsuario);
            cmd.Parameters.AddWithValue("@Monto", monto);
            cmd.Parameters.AddWithValue("@IdTarjeta", idTarjeta);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                string mensaje = reader["Mensaje"].ToString();
                bool exito = Convert.ToInt32(reader["Exito"]) == 1;

                return (mensaje, exito);
            }

            return ("Error inesperado", false);
        }

        // Se llama al SP de transacciones para que se pueda visualizar (leer)
        public async Task<DataTable> ObtenerTransacciones(int? idTransaccion, int? idCuenta, int? idTarjeta, int? idUsuario, DateTime? inicio, DateTime? fin)
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            await conn.OpenAsync();

            using SqlCommand cmd = new SqlCommand("sp_TransaccionBancariaLeer", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@IdTransaccion", (object?)idTransaccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IdCuenta", (object?)idCuenta ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IdTarjeta", (object?)idTarjeta ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Idusuario", (object?)idUsuario ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FechaInicio", (object?)inicio ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FechaFin", (object?)fin ?? DBNull.Value);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
    }
}
