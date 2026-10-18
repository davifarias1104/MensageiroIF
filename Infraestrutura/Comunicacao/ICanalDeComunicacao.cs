using System;
using System.Collections.Generic;

namespace Infraestrutura.Comunicacao
{
    public interface ICanalDeComunicacao
    {
        void Enviar(string destinatario, string mensagem);
        IEnumerable<string> Receber(string destinatario);
    }
}
