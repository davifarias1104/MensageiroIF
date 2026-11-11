using System;

namespace Nucleo.interfaces
{
    public interface ICanalServidor
    {
        event Action<string> LinhaRecebida;
        void Iniciar();
        void Parar();
        void Enviar(string idSessao, string linha);
    }
}
