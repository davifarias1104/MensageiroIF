using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Infraestrutura.comunicacao {
    public static class LeitorDePasta
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
        public static void LerPendentes(string pasta, Action<string> aoLer)
        {
            if (!Directory.Exists(pasta))
                return;

            // eu preciso explicar isso?
            foreach (var arquivo in Directory.EnumerateFiles(pasta, "*.msg").OrderBy(Path.GetFileName, StringComparer.Ordinal))
            {
                string linha;
                try
                {
                    linha = File.ReadAllText(arquivo, Utf8);
                    File.Delete(arquivo);
                    //File.Delete(pasta);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    return;
                }
                aoLer(linha.TrimEnd('\r', '\n'));
            }
        }
    }
}