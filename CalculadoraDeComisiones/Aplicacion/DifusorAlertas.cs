using System;

namespace CalculadoraDeComisiones.Aplicacion
{
    public class DifusorAlertas
    {
        public event Action<string>? AlertaEnviada;

        public void EnviarAlerta(string mensaje)
        {
            AlertaEnviada?.Invoke(mensaje);
        }
    }
}