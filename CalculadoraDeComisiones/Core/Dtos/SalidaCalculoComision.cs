namespace CalculadoraDeComisiones.Core.Dtos
{
    public class SalidaCalculoComision
    {
        public double ComisionFinal { get; set; }
        public string Tier { get; set; } = "";
        public string Pais { get; set; } = "";
        public double TasaUsada { get; set; }
    }
}