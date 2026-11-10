using System.Collections.Generic;
using Nucleo.protocolo;

namespace Servicos.comandos
{
    public interface IManipuladorComando
    {
        string Tipo { get; }
        bool AutenticacaoNecessaria { get; }

        IReadOnlyList<string> Executar(Comando comando, string apelido);
    }
}
