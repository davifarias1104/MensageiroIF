using System.Collections.Generic;
using Nucleo.excecoes;
using Nucleo.interfaces;
using Nucleo.protocolo;

namespace Servicos.comandos
{
    public sealed class ConversasComando : IManipuladorComando
    {
        private readonly IRepositorioDeConversas _conversas;
        public ConversasComando(IRepositorioDeConversas conversas) => _conversas = conversas;

        public string Tipo => "CONVERSAS";
        public bool AutenticacaoNecessaria => true;

        public IReadOnlyList<string> Executar(Comando comando, string apelido)
        {
            if (comando.Campos.Count != 0)
                throw new FormatoInvalidoException("'CONVERSAS' não aceita campos.");

            return _conversas.ListarConversasDe(apelido);
        }
    }
}
