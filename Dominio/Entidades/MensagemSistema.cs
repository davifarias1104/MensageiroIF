using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
