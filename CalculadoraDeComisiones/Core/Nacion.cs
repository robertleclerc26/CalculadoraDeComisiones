namespace CalculadoraDeComisiones.Core
{
    public class Nacion
    {
        public string Nombre { get; set; } = "";
        public string Moneda { get; set; } = "";
        public double TasaBase { get; set; }
        public double TasaBonus { get; set; }
        public double UmbralBonus { get; set; }
    }
}