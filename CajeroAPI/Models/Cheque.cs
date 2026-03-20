namespace CajeroAPI.Models
{
    public class Cheque
    {
        public int IdCuenta { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaCheque { get; set; }
        public string UsuarioOperador { get; set; } 
    }
}
