namespace CajeroAPI.DTO
{
    public class BitacoraRespuestaDTO
    {
        public int IdBitacora { get; set; }
        public int? IdCuenta { get; set; } 
        public int? IdTransaccion { get; set; }
        public int IdTipoTransaccion { get; set; }
        public int? IdUsuarioSistema { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaHora { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal SaldoNuevo { get; set; }
        public string Resultado { get; set; }
        public string? MensajeError { get; set; }
        public DateTime? FechaCheque { get; set; }
        public int? IdTarjeta { get; set; }
    }
}
