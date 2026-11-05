using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cliente
{
    class usuario
    {
        public string Nome { get; set; }
        public string IP { get; set; }

        public usuario(string N, string P)
        {
            Nome = N;
            IP = P;
        }

        public RichTextBox MinhaTelaRecebimentos;
    }
}
