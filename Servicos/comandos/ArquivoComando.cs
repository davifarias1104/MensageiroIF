using Nucleo.protocolo;
using System.Collections.Generic;

namespace Servicos.comandos
{
    public sealed class ArquivoComando : IManipuladorComando
    {
        public ArquivoComando() { }

        public string Tipo => "ARQUIVO";

        public bool AutenticacaoNecessaria => true;

        public IReadOnlyList<string> Executar(Comando comando, string apelido)
        {

            
            return new List<string>();
        }
    }
}
