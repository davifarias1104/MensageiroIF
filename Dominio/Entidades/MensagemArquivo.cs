using System;

namespace Dominio.Entidades
{
    public class MensagemArquivo : Mensagem
    {
        public string NomeArquivo { get; }

        public MensagemArquivo(
            string remetente,
            string destinatario,
            DateTime dataHora,
            string conteudo,
            string nomeArquivo) : base(remetente, destinatario, dataHora, conteudo)
        {
            NomeArquivo = nomeArquivo;
        }
    }
}
