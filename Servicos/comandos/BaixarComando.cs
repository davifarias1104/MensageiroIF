using Nucleo.excecoes;
using Nucleo.protocolo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Servicos.comandos
{
    public sealed class BaixarComando : IManipuladorComando
    {
        private readonly string _pastaArquivos;
        public BaixarComando(string pastaDados)
        {
            _pastaArquivos = Path.Combine(pastaDados, "arquivos");
        }

        public string Tipo => "BAIXAR";

        public bool AutenticacaoNecessaria => true;

        public IReadOnlyList<string> Executar(Comando comando, string apelido)
        {
            if (comando.Campos.Count != 1)
                throw new FormatoInvalidoException("'BAIXAR' exige 1 campo.");

            string nomeU = comando.Campos[0].Trim();

            string caminho = Path.Combine(_pastaArquivos, nomeU);

            if (!File.Exists(caminho))
                throw new FormatoInvalidoException("Arquivo não encontrado.");

            byte[] bytes = File.ReadAllBytes(caminho);
            string base64 = Convert.ToBase64String(bytes);

            int id = nomeU.IndexOf('_');
            string nomeO = id >= 0 ? nomeU.Substring(id + 1) : nomeU;

            return new[] { nomeO, base64 };
        }
    }
}
