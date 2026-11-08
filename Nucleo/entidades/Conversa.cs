using System;

namespace Nucleo.entidades
{
    public class Conversa
    {
        public string Usuario1 { get; }
        public string Usuario2 { get; }

        public string Chave => $"{Usuario1}--{Usuario2}";

        public Conversa(string a, string b)
        {
            a = a.ToLowerInvariant();
            b = b.ToLowerInvariant();

            if (a == b)
                throw new ArgumentException("Conversa Inválida");

            // Organiza por ordem alfabetica (Ordem de Usuários não importa)
            if (string.CompareOrdinal(a, b) < 0)
            {
                Usuario1 = a;
                Usuario2 = b;
            }
            else
            {
                Usuario1 = b;
                Usuario2 = a;
            }
        }


        /*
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

        public void AdicionarMensagem(Mensagem mensagem)
        {
            Mensagens.Add(mensagem);
        }
        */
    }
}
