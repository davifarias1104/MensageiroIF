using System;

namespace Dominio.Entidades
{
    public class MensagemTexto : Mensagem
    {
        public override TipoMensagem Tipo => TipoMensagem.Texto;
        public override string Conteudo { get; }

        public MensagemTexto(
            string remetente,
            string destinatario,
            DateTime dataHora,
            string conteudo) : base(remetente, destinatario, dataHora)
        {
            Conteudo = conteudo;
        }
    }
}
