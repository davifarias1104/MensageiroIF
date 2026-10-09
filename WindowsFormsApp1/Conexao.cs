using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    class Conexao<T>
    {
        public Contato remetente;
        public Contato destinatario;
        T mensagem;
        public static int chaveCriptografia = 137;

        public Conexao(Contato contato1, Contato contato2)
        {
            remetente = contato1;
            destinatario = contato2;
        }

        public void Enviar(T mensagem, Contato destinatario, Contato remetente)
        {
            int intValor = 0;
            if (int.TryParse(mensagem.ToString(), out intValor))
            {
                destinatario.MinhaTelaRecebimentos.Text +=
                String.Format("{0: - 10} recebe mensagem de {1: - 10} :", destinatario.Nome,
                remetente.Nome)
                + String.Format(" \n- {0} \n", (intValor / Conexao<int>.chaveCriptografia).ToString());

            }
            else
            {
                destinatario.MinhaTelaRecebimentos.Text +=
                String.Format("{0: - 10} recebe mensagem de {1: - 10} :", destinatario.Nome,
                remetente.Nome)
                + String.Format(" \n- {0} \n", mensagem.ToString());
            }
        }
    }
}
