using System;

namespace Dominio.Entidades.Entidades
{
    public class MensagemSistema : Mensagem
    {
        public override TipoMensagem Tipo => TipoMensagem.Sistema;
        public override string Conteudo { get; }

        public MensagemSistema(
            string destinatario,
            DateTime dataHora,
            string conteudo) : base("SISTEMA", destinatario, dataHora)
        {
            Conteudo = conteudo;
        }
    }
}
