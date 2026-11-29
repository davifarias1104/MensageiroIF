using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Nucleo.entidades;
using Nucleo.excecoes;
using Nucleo.interfaces;
using Nucleo.protocolo;

namespace Servicos.comandos
{
    public sealed class SairComando : IManipuladorComando
    {
        SessaoService _sessao;

        public SairComando(SessaoService sessao) => _sessao = sessao;

        public string Tipo => "SAIR";

        public bool AutenticacaoNecessaria => true;

        public IReadOnlyList<string> Executar(Comando comando, string apelido)
        {
            if (comando.Campos.Count != 1)
                throw new FormatoInvalidoException("'SAIR' exige 1 campo.");

            _sessao.Remover(comando.IdSessao);

            return Array.Empty<string> ();
        }
    }
}
