using Nucleo.entidades;
using System.Collections.Generic;

namespace Nucleo.interfaces
{
    public interface IRepositorioDeUsuarios
    {
        bool Existe(string apelido);
        void Salvar(Usuario usuario);
        IReadOnlyList<string> ListarTodos();
    }
}
