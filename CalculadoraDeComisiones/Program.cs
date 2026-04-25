using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Blazored.LocalStorage;
using CalculadoraDeComisiones.Aplicacion;
using CalculadoraDeComisiones.Core;

namespace CalculadoraDeComisiones
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddBlazoredLocalStorage();
            builder.Services.AddScoped<IDatosPaises, DatosPaisesImpl>();
            builder.Services.AddScoped<ILogicaComision, LogicaComisionImpl>();
            builder.Services.AddScoped<IServicioAutenticacionUsuario, ServicioAutenticacionUsuarioImpl>();
            builder.Services.AddScoped<IServicioTransacciones, ServicioTransaccionesImpl>();
            builder.Services.AddScoped<DifusorAlertas>();

            await builder.Build().RunAsync();
        }
    }
}