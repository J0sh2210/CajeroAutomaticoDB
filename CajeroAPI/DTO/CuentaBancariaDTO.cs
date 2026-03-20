namespace CajeroAPI.DTO
{
    public class CuentaBancariaDTO
    {
        public string NumeroCuenta { get; set; }
        public int IdTipoCuenta { get; set; }
        public decimal Saldo { get; set; }
        public int IdCuentaHabiente { get; set; }
        public int IdUsuarioLogueado { get; set; }
    }
}
