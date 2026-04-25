using CalculadoraDeComisiones.Core;
using CalculadoraDeComisiones.Core.Dtos;

namespace CalculadoraDeComisiones.Aplicacion
{
    public class ServicioAutenticacionUsuarioImpl : IServicioAutenticacionUsuario
    {
        private Vendedor? usuarioActual;

        public Vendedor? IniciarSesion(EntradaInicioSesion input)
        {
            if (input.Correo == "admin@comisiones.com" && input.Contrasena == "admin")
                usuarioActual = new Vendedor { Nombre = "Administrador", Correo = input.Correo, Rol = "Admin" };
            else if (input.Correo == "vendedor@comisiones.com" && input.Contrasena == "vendedor")
                usuarioActual = new Vendedor { Nombre = "Vendedor", Correo = input.Correo, Rol = "Vendedor" };
            else
                usuarioActual = null;
            return usuarioActual;
        }

        public void CerrarSesion() => usuarioActual = null;

        public Vendedor? UsuarioActual => usuarioActual;
    }
}