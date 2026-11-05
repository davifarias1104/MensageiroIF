using System;
using System.Collections.Generic;
using Nucleo.Entidades;

namespace Nucleo.Interfaces
{
    public interface IRepositorioDeMensagens
    {
        void Salvar(Mensagem mensagem);
        IReadOnlyList<Mensagem> ObterHistorico(
            string usuario1,
            string usuario2);
    }
}
