namespace CajeroAPI.DTO
{
    public class TarjetaDTO
    {
        public string NumeroTarjeta { get; set; }
        public string CVV { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int IdCuenta { get; set; }
    }
}
