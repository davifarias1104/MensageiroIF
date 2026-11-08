using System;
using System.IO;
using System.Text;

namespace Infraestrutura.comunicacao {
    public static class EscritorAtomico
    {
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        public static void Gravar(string pasta, string linha)
        {
            Directory.CreateDirectory(pasta);

            var nome = $"{DateTime.UtcNow.Ticks:D19}_{Guid.NewGuid():N}";
            var tmp = Path.Combine(pasta, nome + ".tmp");

            File.WriteAllText(tmp, linha, Utf8);
            File.Move(tmp, Path.Combine(pasta, nome + ".msg"));
        }
    }
}
