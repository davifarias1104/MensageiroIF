using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Conversa
    {
        public Usuario Usuario1 { get; }
        public Usuario Usuario2 { get; }

        private List<Mensagem> mensagens;

        public Conversa(Usuario usuario1, Usuario usuario2)
        {
            Usuario1 = usuario1;
            Usuario2 = usuario2;
            mensagens = new List<Mensagem>();
        }

        public void Enviar(Usuario remetente, string texto)
        {
            mensagens.Add(new MensagemTexto(remetente, texto));
        }

        public void MostrarMensagens()
        {
            foreach (Mensagem mensagem in mensagens)
            {
                if (mensagem is MensagemTexto texto)
                {
                    Console.WriteLine(
                        $"{texto.DataHora:HH:mm} - {texto.Remetente.Apelido}: {texto.Texto}"
                    );
                }
            }
        }
    }
}
