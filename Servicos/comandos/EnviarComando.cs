using System.Collections.Generic;
using Nucleo.excecoes;
using Nucleo.protocolo;

namespace Servicos.comandos
{
    public sealed class EnviarComando : IManipuladorComando
    {
        private readonly MensagemService _mensagens;
        public EnviarComando(MensagemService mensagens) => _mensagens = mensagens;

        public string Tipo => "ENVIAR";
        public bool AutenticacaoNecessaria => true;

        public IReadOnlyList<string> Executar(Comando comando, string apelido)
        {
            // Destinatario | TipoMensagem | Texto | NomeArquivo
            if (comando.Campos.Count != 4)
                throw new FormatoInvalidoException("'ENVIAR' exige 4 campos.");

            var mensagem = _mensagens.Enviar(autor: apelido, destinatario: comando.Campos[0], tipo: comando.Campos[1], texto: comando.Campos[2], nomeArquivo: comando.Campos[3]);

            return new[] { mensagem.DataHora.ToString("O") };
        }
    }
}
