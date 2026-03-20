namespace CajeroAPI.DTO
{
    public class NotaDebitoDTO
    {
        public int IdCuenta { get; set; }
        public int IdUsuarioSistema { get; set; }
        public decimal Monto { get; set; }
        public int IdTarjeta { get; set; }
    }
}
