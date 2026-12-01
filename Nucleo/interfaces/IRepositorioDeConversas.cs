using System.Collections.Generic;

namespace Nucleo.interfaces
{
    public interface IRepositorioDeConversas
    {
        // Apelidos das pessoas com quem o usuário já trocou mensagens
        IReadOnlyList<string> ListarConversasDe(string apelido);
    }
}
