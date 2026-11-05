using System;
using System.Collections.Generic;
using Nucleo.entidades;

namespace Nucleo.interfaces
{
    public interface IRepositorioDeMensagens
    {
        void Salvar(Mensagem mensagem);
        IReadOnlyList<Mensagem> ObterHistorico(
            string usuario1,
            string usuario2);
    }
}
