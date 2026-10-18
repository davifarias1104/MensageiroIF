using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
