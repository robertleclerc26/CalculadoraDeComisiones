using CalculadoraDeComisiones.Core;
using CalculadoraDeComisiones.Core.Dtos;
using System.Linq;

namespace CalculadoraDeComisiones.Aplicacion
{
    public class LogicaComisionImpl : ILogicaComision
    {
        private readonly IDatosPaises _datosPaises;

        public LogicaComisionImpl(IDatosPaises datosPaises)
        {
            _datosPaises = datosPaises;
        }

        public SalidaCalculoComision Calcular(EntradaCalculoComision input)
        {
            var pais = _datosPaises.ObtenerPaises().FirstOrDefault(p => p.Nombre == input.Pais);
            if (pais == null)
                return new SalidaCalculoComision
                {
                    ComisionFinal = 0,
                    Tier = "Sin país",
                    Pais = input.Pais,
                    TasaUsada = 0
                };

            double ventasNetas = input.VentasTotales - input.Descuentos;
            double tasa = pais.TasaBase;
            string tier = "Standard";

            if (ventasNetas >= pais.UmbralBonus)
            {
                tasa += pais.TasaBonus;
                tier = "Bonificado";
            }

            return new SalidaCalculoComision
            {
                ComisionFinal = ventasNetas * tasa,
                Tier = tier,
                Pais = pais.Nombre,
                TasaUsada = tasa
            };
        }
    }
}