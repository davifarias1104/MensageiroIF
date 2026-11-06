using Nucleo.entidades;
using Nucleo.interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestrutura.persistencia
{
    public class RepositorioEmArquivo : IRepositorioDeMensagens
    {
        private const string Arquivo = "historico.txt";

        public IReadOnlyList<Mensagem> ObterHistorico(string usuario1, string usuario2)
        {
            throw new NotImplementedException();
        }

        public void Salvar(Mensagem mensagem)
        {
            File.AppendAllText(Arquivo, mensagem.Conteudo + Environment.NewLine);
        }
    }
}
