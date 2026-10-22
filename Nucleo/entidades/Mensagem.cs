using Nucleo;
using System;
using System.IO;

namespace Dominio.Entidades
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
                throw new MensageiroException();

            if (string.IsNullOrWhiteSpace(destinatario))
                throw new MensageiroException();

            Remetente = remetente;
            Destinatario = destinatario;
            DataHora = dataHora;
        }
    }
}
