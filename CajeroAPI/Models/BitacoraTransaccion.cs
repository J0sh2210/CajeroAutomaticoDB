namespace CajeroAPI.Models
{
    public class BitacoraTransaccion
    {
        public int IdCuenta { get; set; }
        public int? IdTransaccion { get; set; } = null;
        public int IdTipoTransaccion { get; set; }
        public int IdUsuarioSistema { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaHora { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal SaldoNuevo { get; set; }
        public string Resultado { get; set; }
        public string? MensajeError { get; set; } = null;
        public DateTime? FechaCheque { get; set; } = null;
        public int? IdTarjeta { get; set; } = null;
    }
}
