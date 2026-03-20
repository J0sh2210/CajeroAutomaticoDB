namespace CajeroAPI.DTO
{
    public class ChequeDTO
    {
        public int IdCuenta { get; set; }
        public int IdUsuarioSistema { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaCheque { get; set; }
    }
}
