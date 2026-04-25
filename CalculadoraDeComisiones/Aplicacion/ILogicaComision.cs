using CalculadoraDeComisiones.Core.Dtos;

namespace CalculadoraDeComisiones.Aplicacion
{
    public interface ILogicaComision
    {
        SalidaCalculoComision Calcular(EntradaCalculoComision input);
    }
}