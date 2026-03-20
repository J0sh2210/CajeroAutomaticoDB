namespace CajeroAPI.Models
{
    public class CuentaHabiente
    {
        public int IdCuentaHabiente {  get; set; }
        public string PrimerNombre { get; set; } 
        public string? SegundoNombre { get; set; } = null;
        public string PrimerApellido { get; set; } 
        public string? SegundoApellido { get; set; } = null;
        public string DPI { get; set; } 
        public string? Correo { get; set; } = null; 
        public string Estado { get; set; }
    }
}
