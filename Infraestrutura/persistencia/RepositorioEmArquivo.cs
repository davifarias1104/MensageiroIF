using Nucleo.Entidades;
using Nucleo.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestrutura.persistencia
{
    internal class RepositorioEmArquivo : IRepositorioDeMensagens
    {
        private const string Arquivo = "historico.txt";

        public IReadOnlyList<Mensagem> ObterHistorico(string usuario1, string usuario2)
        {
            throw new NotImplementedException();
        }

        public void Salvar(Mensagem mensagem)
        {
            if (!File.Exists(Arquivo))
            {
                Stream saida = File.Open(Arquivo, FileMode.Create);
                StreamWriter escritor = new StreamWriter(saida);
                escritor.WriteLine("teste");
                escritor.Close();
                saida.Close();
            }
        }
    }
}
