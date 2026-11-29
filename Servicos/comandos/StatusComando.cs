using Nucleo.entidades;
using Nucleo.excecoes;
using Nucleo.protocolo;
using System.Collections.Generic;

namespace Servicos.comandos
{
    public sealed class StatusComando : IManipuladorComando
    {
        private readonly SessaoService _sessao;

        public StatusComando(SessaoService sessao) => _sessao = sessao;

        public string Tipo => "STATUS";

        public bool AutenticacaoNecessaria => true;

        public IReadOnlyList<string> Executar(Comando comando, string apelido)
        {
            if (comando.Campos.Count != 1)
                throw new FormatoInvalidoException("'STATUS' exige 1 campo.");

            string contato = comando.Campos[0];

            if (!Usuario.EhValido(contato))
                throw new FormatoInvalidoException("Apelido inválido.");

            string online = _sessao.SessaoDe(contato) is null ? "OFFLINE" : "ONLINE";

            return new[] { online };
        }
    }
}
