using Blazored.LocalStorage;
using CalculadoraDeComisiones.Core;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CalculadoraDeComisiones.Aplicacion
{
    public class DatosPaisesImpl : IDatosPaises
    {
        private readonly ILocalStorageService _localStorage;
        private const string Key = "paises";
        private List<Nacion> _paises = new();

        public DatosPaisesImpl(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        public async Task CargarAsync()
        {
            _paises = await _localStorage.GetItemAsync<List<Nacion>>(Key) ?? new();
        }

        private async Task GuardarAsync()
        {
            await _localStorage.SetItemAsync(Key, _paises);
        }

        public List<Nacion> ObtenerPaises() => _paises;

        public async Task AgregarNacionAsync(Nacion pais)
        {
            _paises.Add(pais);
            await GuardarAsync();
        }

        public async Task EditarNacionAsync(Nacion pais)
        {
            var existente = _paises.FirstOrDefault(x => x.Nombre == pais.Nombre);
            if (existente != null)
            {
                existente.Moneda = pais.Moneda;
                existente.TasaBase = pais.TasaBase;
                existente.TasaBonus = pais.TasaBonus;
                existente.UmbralBonus = pais.UmbralBonus;
            }
            await GuardarAsync();
        }

        public async Task EliminarNacionAsync(string nombre)
        {
            var existente = _paises.FirstOrDefault(x => x.Nombre == nombre);
            if (existente != null)
                _paises.Remove(existente);
            await GuardarAsync();
        }
    }
}