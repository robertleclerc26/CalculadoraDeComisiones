using Blazored.LocalStorage;
using CalculadoraDeComisiones.Core.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CalculadoraDeComisiones.Aplicacion
{
    public class ServicioTransaccionesImpl : IServicioTransacciones
    {
        private readonly ILocalStorageService _localStorage;
        private const string Key = "transacciones";

        public ServicioTransaccionesImpl(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        public async Task<List<Transaccion>> ObtenerTransaccionesAsync()
        {
            return await _localStorage.GetItemAsync<List<Transaccion>>(Key) ?? new();
        }

        public async Task GuardarTransaccionAsync(Transaccion transaccion)
        {
            var lista = await ObtenerTransaccionesAsync();
            lista.Insert(0, transaccion);
            await _localStorage.SetItemAsync(Key, lista);
        }
    }
}