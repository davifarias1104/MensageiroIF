using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class MensagemArquivo : Mensagem
    {
        public string NomeArquivo { get; }

        public MensagemArquivo(Usuario remetente, string nomeArquivo, string texto) : base(remetente, texto)
        {
            NomeArquivo = nomeArquivo;
        }
    }
}
