using System;

namespace Dominio
{
    public class MensagemTexto : Mensagem
    {
        public string Texto { get; set; }

        public MensagemTexto(Usuario remetente, string texto)
            : base(remetente, texto)
        {
            Texto = texto;
        }

        public override string ToString()
        {
            return $"{DataHora:HH:mm} - {Remetente.Apelido}: {Texto}";
        }
    }
}
