using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    class Contato
    {
        public string Nome { get; set; }
        public string IP { get; set; }

        public Contato(string N, string P)
        {
            Nome = N;
            IP = P;
        }

        public RichTextBox MinhaTelaRecebimentos;

    }
}
