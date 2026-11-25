using System.Collections.Generic;
using Nucleo.interfaces;
using Nucleo.protocolo;

namespace Servicos.comandos
{
    public sealed class ContatosComando : IManipuladorComando
    {
        private readonly IRepositorioDeUsuarios _usuarios;
        public ContatosComando(IRepositorioDeUsuarios usuarios) => _usuarios = usuarios;

        public string Tipo => "CONTATOS";
        public bool AutenticacaoNecessaria => true;

        public IReadOnlyList<string> Executar(Comando comando, string apelido = null)
        {
            return _usuarios.ListarTodos();
        }
    }
}
