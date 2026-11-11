using Nucleo.excecoes;
using System;

namespace Nucleo.entidades
{
    public abstract class Mensagem
    {
        public enum TipoMensagem { Texto, Sistema, Arquivo }
        public string Remetente { get; }
        public string Destinatario { get; }
        public DateTime DataHora { get; }
        public abstract TipoMensagem Tipo { get; }
        public abstract string Conteudo { get; }
        public virtual string NomeArquivo { get; } = null;

        protected Mensagem(
            string remetente,
            string destinatario,
            DateTime dataHora)
        {
            if (string.IsNullOrWhiteSpace(remetente))
                throw new NaoAutenticadoException();

            if (string.IsNullOrWhiteSpace(destinatario))
                throw new UsuarioInexistenteException(destinatario);

            Remetente = remetente;
            Destinatario = destinatario;
            DataHora = dataHora;
        }
    }
}
