namespace CajeroAPI.Models
{
    public class TransaccionBancaria
    {
        public int IdCuenta { get; set; }
        public int IdTipoTransaccion { get; set; }
        public int IdUsuarioSistema { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaHora { get; set; }
        public DateTime? FechaCheque { get; set; } = null; 
        public int? IdTarjeta { get; set; } = null;
    }
}
