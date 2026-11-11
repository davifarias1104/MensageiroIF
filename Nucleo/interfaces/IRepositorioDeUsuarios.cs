using Nucleo.entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nucleo.interfaces
{
    public interface IRepositorioDeUsuarios
    {
        bool Existe(string apelido);
        void Adicionar(Usuario usuario);
    }
}
