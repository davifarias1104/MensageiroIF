using System;
using System.Collections.Generic;

namespace Nucleo.entidades
{
    public class Conversa
    {
        /*
        public string Usuario1 { get; }
        public string Usuario2 { get; }

        public List<Mensagem> Mensagens { get; } = new List<Mensagem>();

        public Conversa(string usuario1, string usuario2)
        {
            Usuario1 = usuario1;
            Usuario2 = usuario2;
        }

        public void AdicionarMensagem(Mensagem mensagem)
        {
            Mensagens.Add(mensagem);
        }
        */

        public Usuario Usuario1;
        public Usuario Usuario2;

        public Conversa(Usuario usuario1, Usuario usuario2)
        {
            Usuario1 = usuario1;
            Usuario2 = usuario2;
        }

        //Arrumar
        public String Enviar(String mensagem, Usuario destinatario, Usuario remetente)
        {
            return String.Format($"{remetente.Apelido}: {mensagem.ToString()}\n");
        }
    }
}
