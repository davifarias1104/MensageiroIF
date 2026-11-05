using Nucleo.entidades;
using System;
using System.Collections.Generic;

namespace Nucleo.entidades
{
    public class Conversa<T>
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

        public Usuario remetente;
        public Usuario destinatario;
        T mensagem;
        public static int chaveCriptografia = 137;

        public Conversa(Usuario usuario1, Usuario usuario2)
        {
            remetente = usuario1;
            destinatario = usuario2;
        }

        public String Enviar(T mensagem, Usuario destinatario, Usuario remetente)
        {
            int intValor = 0;
            if (int.TryParse(mensagem.ToString(), out intValor))
            {
                repos
                return String.Format($"{remetente.Apelido}: ") + String.Format($"{(intValor / Conversa<int>.chaveCriptografia).ToString()} \n");
            }
            else
            {
                return String.Format($"{remetente.Apelido}: ") + String.Format($"{mensagem.ToString()} \n");
            }
        }
    }
}
