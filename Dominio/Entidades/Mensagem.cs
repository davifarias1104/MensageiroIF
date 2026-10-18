using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
