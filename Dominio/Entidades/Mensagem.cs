using System;

namespace Dominio.Entidades
{
    public abstract class Mensagem
    {
        // Trocado de atributos para usar sistema de protocolo
        public string Remetente { get; }
        public string Destinatario { get; }
        public DateTime DataHora { get; }
        public string Conteudo { get; }
        

        protected Mensagem(
            string remetente,
            string destinatario,
            DateTime dataHora,
            string conteudo)
        {
            Remetente = remetente;
            Destinatario = destinatario;
            DataHora = DateTime.Now;
            Conteudo = conteudo;
        }
    }
}
