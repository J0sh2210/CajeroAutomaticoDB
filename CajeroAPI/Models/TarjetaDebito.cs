namespace CajeroAPI.Models
{
    public class TarjetaDebito
    {
        public int IdTarjeta {  get; set; }
        public string NumeroTarjeta { get; set; } 
        public string CVV { get; set; } 
        public DateTime FechaVencimiento { get; set; }
        public string Estado {  get; set; }
        public int IdCuenta { get; set; }

    }
}
