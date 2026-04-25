namespace CalculadoraDeComisiones.Core.Dtos
{
    public class Transaccion
    {
        public string Vendedor { get; set; } = "";
        public string Pais { get; set; } = "";
        public string Mes { get; set; } = "";
        public int Ano { get; set; }
        public double VentasTotales { get; set; }
        public double Descuentos { get; set; }
        public double Comision { get; set; }
        public string Tier { get; set; } = "";
        public double TasaUsada { get; set; }
    }
}