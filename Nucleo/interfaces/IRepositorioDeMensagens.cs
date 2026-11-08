using System.Collections.Generic;
using Nucleo.entidades;

namespace Nucleo.interfaces
{
    public interface IRepositorioDeMensagens
    {
        void Salvar(Conversa conversa, Mensagem mensagem);
        IReadOnlyList<Mensagem> ObterHistorico(Conversa conversa);
    }
}
