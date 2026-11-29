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
        private readonly Roteador _roteador;

        public SairComando(SessaoService sessao, Roteador roteador)
        {
            _sessao = sessao;
            _roteador = roteador;
        }

        public string Tipo => "SAIR";

        public bool AutenticacaoNecessaria => false;

        public IReadOnlyList<string> Executar(Comando comando, string apelido)
        {
            var apelidoSaindo = _sessao.ApelidoDe(comando.IdSessao);

            if (apelidoSaindo is null)
                return Array.Empty<string>();

            _sessao.Remover(comando.IdSessao);
            _roteador.Presenca(comando.IdSessao, apelidoSaindo, online: false);

            return Array.Empty<string>();
        }
    }
}
