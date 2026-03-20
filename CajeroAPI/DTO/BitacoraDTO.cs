namespace CajeroAPI.DTO
{
    public class BitacoraDTO
    {
        public int? IdBitacoraTransaccion { get; set; } = null;
        public int? IdCuenta { get; set; } = null;
        public string? Resultado { get; set; } = null;
        public int? IdTarjeta { get; set; } = null;
        public int? IdUsuarioSistema { get; set; } = null;
        public string? FechaInicio { get; set; } = null;
        public string? FechaFin { get; set; } = null; 
    }
}
