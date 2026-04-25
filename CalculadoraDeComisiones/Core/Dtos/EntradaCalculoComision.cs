namespace CalculadoraDeComisiones.Core.Dtos
{
    public class EntradaCalculoComision
    {
        public string Vendedor { get; set; } = "";
        public string Pais { get; set; } = "";
        public double VentasTotales { get; set; }
        public double Descuentos { get; set; }
        public string Mes { get; set; } = "";
        public int Ano { get; set; }
    }
}