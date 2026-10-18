using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entidades
{
    public class Conversa
    {
        public string Usuario1 { get; }
        public string Usuario2 { get; }

        public List<Mensagem> Mensagens { get; } = new List<Mensagem>();

        public Conversa(string usuario1, string usuario2)
        {
            Usuario1 = usuario1;
            Usuario2 = usuario2;
        }

        public void AdicionarMensagem(Mensagem mensagem)
        {
            Mensagens.Add(mensagem);
        }
    }
}
