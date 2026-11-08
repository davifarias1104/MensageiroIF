using System;

namespace Nucleo.interfaces
{
    public interface ICanalCliente
    {
        event Action<string> LinhaRecebida;
        string IdSessao { get; }
        void Iniciar();
        void Parar();
        void Enviar(string linha);
    }
}
