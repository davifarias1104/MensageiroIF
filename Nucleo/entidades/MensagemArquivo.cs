using System;

namespace Nucleo.entidades
{
    public class MensagemArquivo : Mensagem
    {
        public override string NomeArquivo { get; }
        public override TipoMensagem Tipo => TipoMensagem.Arquivo;
        public override string Conteudo { get; }

        public MensagemArquivo(
            string remetente,
            string destinatario,
            DateTime dataHora,
            string conteudo,
            string nomeArquivo) : base(remetente, destinatario, dataHora)
        {
            NomeArquivo = nomeArquivo;
            Conteudo = conteudo;
        }
    }
}
