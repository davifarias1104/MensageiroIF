using System;

namespace Dominio.Entidades
{
    public class MensagemTexto : Mensagem
    {
        public MensagemTexto(
            string remetente,
            string destinatario,
            DateTime dataHora,
            string conteudo)
            : base(remetente, destinatario, dataHora, conteudo) { }
    }
}
