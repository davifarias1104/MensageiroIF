using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nucleo
{
    public class MensageiroException : Exception
    {

    }

    public class ApelidoEmUsoException : MensageiroException
    {

    }

    public class FormatoInvalidoException : MensageiroException
    {

    }

    public class NaoAutenticadoException : MensageiroException
    {

    }

    public class UsuarioInexistenteException : MensageiroException
    {

    }
}
