using System;

namespace Nucleo.excecoes
{
    public abstract class MensageiroException : Exception
    {
        public string Codigo { get; }
        protected MensageiroException(string codigo, string mensagem) : base(mensagem) => Codigo = codigo;
    }

    public sealed class ApelidoEmUsoException : MensageiroException
    {
        public ApelidoEmUsoException(string apelido) : base(Nucleo.protocolo.CodigosErro.ApelidoEmUso, $"O nome '{apelido}' já está em uso.") { }
    }

    public sealed class FormatoInvalidoException : MensageiroException
    {
        public FormatoInvalidoException(string mensagem) : base("FORMATO_INVALIDO", mensagem) { }
    }

    public sealed class NaoAutenticadoException : MensageiroException
    {
        public NaoAutenticadoException() : base("NAO_AUTENTICADO", "É preciso entrar no sistema antes.") { }
    }

    public sealed class UsuarioInexistenteException : MensageiroException
    {
        public UsuarioInexistenteException(string apelido) : base("DESTINATARIO_INEXISTENTE", $"O usuário '{apelido}' não existe.") { }
    }
}
