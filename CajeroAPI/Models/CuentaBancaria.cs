namespace CajeroAPI.Models
{
    public class CuentaBancaria
    {
        public int IdCuenta { get; set; }
        public string NumeroCuenta { get; set; } 
        public int IdTipoCuenta { get; set; } 
        public decimal SaldoActual { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Estado {  get; set; }
        public int IdCuentaHabiente { get; set; }
        
    }
}
