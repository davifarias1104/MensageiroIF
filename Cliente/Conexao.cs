using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cliente
{
    class Conexao<T>
    {
        public usuario remetente;
        public usuario destinatario;
        T mensagem;
        public static int chaveCriptografia = 137;

        public Conexao(usuario usuario1, usuario usuario2)
        {
            remetente = usuario1;
            destinatario = usuario2;
        }

        public void Enviar(T mensagem, usuario destinatario, usuario remetente)
        {
            int intValor = 0;
            if (int.TryParse(mensagem.ToString(), out intValor))
            {
                destinatario.MinhaTelaRecebimentos.Text +=
                String.Format($"{remetente.Nome}: ") + String.Format($"{(intValor / Conexao<int>.chaveCriptografia).ToString()} \n");

            }
            else
            {
                destinatario.MinhaTelaRecebimentos.Text +=
                String.Format($"{remetente.Nome}: ") + String.Format($"{mensagem.ToString()} \n");
            }
        }
    }
}
