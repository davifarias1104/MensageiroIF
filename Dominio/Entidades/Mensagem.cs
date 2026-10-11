using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Mensagem
    {
        public Usuario Remetente { get; }
        public string Texto { get; }
        public DateTime DataHora { get; }

        public Mensagem(Usuario remetente, string texto)
        {
            Remetente = remetente;
            DataHora = DateTime.Now;
            Texto = texto;
        }
    }
}
