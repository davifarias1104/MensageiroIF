using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class MensagemInvalidaException : Exception
    {
        public MensagemInvalidaException(string mensagem) : base(mensagem)
        {
            Console.WriteLine(mensagem);
        }
    }
}
