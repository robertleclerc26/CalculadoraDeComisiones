using CalculadoraDeComisiones.Core;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CalculadoraDeComisiones.Aplicacion
{
    public interface IDatosPaises
    {
        List<Nacion> ObtenerPaises();
        Task CargarAsync();
        Task AgregarNacionAsync(Nacion pais);
        Task EditarNacionAsync(Nacion pais);
        Task EliminarNacionAsync(string nombre);
    }
}