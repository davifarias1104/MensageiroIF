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

        public IReadOnlyList<string> Executar(Comando c, string apelido)
        {
            // Destinatario | TipoMensagem | Texto | NomeArquivo
            if (c.Campos.Count != 4)
                throw new FormatoInvalidoException("'ENVIAR' exige 4 campos.");

            var mensagem = _mensagens.Enviar(autor: apelido, destinatario: c.Campos[0], tipo: c.Campos[1], texto: c.Campos[2], nomeArquivo: c.Campos[3]);

            return new[] { mensagem.DataHora.ToString("O") };
        }
    }
}
