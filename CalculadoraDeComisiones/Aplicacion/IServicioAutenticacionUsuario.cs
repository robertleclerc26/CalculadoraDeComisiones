using CalculadoraDeComisiones.Core;
using CalculadoraDeComisiones.Core.Dtos;

namespace CalculadoraDeComisiones.Aplicacion
{
    public interface IServicioAutenticacionUsuario
    {
        Vendedor? IniciarSesion(EntradaInicioSesion input);
        void CerrarSesion();
        Vendedor? UsuarioActual { get; }
    }
}