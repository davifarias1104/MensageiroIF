using System;
using System.Collections.Generic;
using Nucleo.protocolo;

namespace Servicos.comandos
{
    public sealed class SairComando : IManipuladorComando
    {
        SessaoService _sessao;
        private readonly Roteador _roteador;
        private readonly AvisoService _avisos;

        public SairComando(SessaoService sessao, Roteador roteador, AvisoService avisos)
        {
            _sessao = sessao;
            _roteador = roteador;
            _avisos = avisos;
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
            _avisos.AvisarSaida(comando.IdSessao, apelidoSaindo);

            return Array.Empty<string>();
        }
    }
}
