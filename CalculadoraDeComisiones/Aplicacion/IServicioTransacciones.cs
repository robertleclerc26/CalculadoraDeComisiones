using CalculadoraDeComisiones.Core.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CalculadoraDeComisiones.Aplicacion
{
    public interface IServicioTransacciones
    {
        Task GuardarTransaccionAsync(Transaccion transaccion);
        Task<List<Transaccion>> ObtenerTransaccionesAsync();
    }
}