using System;

namespace Dominio.Entidades.Entidades
{
    public class MensagemSistema : Mensagem
    {
        public MensagemSistema(
            string destinatario,
            DateTime dataHora,
            string conteudo)
            : base("SISTEMA", destinatario, dataHora, conteudo) { }
    }
}
