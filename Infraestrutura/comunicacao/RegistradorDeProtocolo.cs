using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Infraestrutura.comunicacao
{
    // Grava em um arquivo de texto cada linha de protocolo que passa pelo servidor.
    // Formato: data UTC | direção | sessão (8 primeiros caracteres) | tipo | linha
    public sealed class RegistradorDeProtocolo
    {
        private const int LimiteCampo = 100;
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
        private readonly string _caminho;
        private readonly object _trava = new object();

        public RegistradorDeProtocolo(string caminho)
        {
            _caminho = caminho;

            string pasta = Path.GetDirectoryName(caminho);
            if (!string.IsNullOrEmpty(pasta))
                Directory.CreateDirectory(pasta);
        }

        public void Registrar(string direcao, string linha)
        {
            string[] partes = (linha ?? string.Empty).Split('|');

            string sessao = partes.Length > 1 ? Cortar(partes[1], 8) : "-";
            string tipo = partes.Length > 2 ? partes[2] : "?";

            // Campos enormes (conteúdo base64 de arquivos) são abreviados no registro
            string resumo = string.Join("|", partes.Skip(3).Select(Resumir));

            Gravar($"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff} | {direcao,-8} | {sessao} | {tipo,-9} | {resumo} ");
        }

        public void Evento(string texto)
        {
            Gravar($"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff} | SISTEMA  | {texto}");
        }

        private void Gravar(string registro)
        {
            // Várias threads escrevem (leitores de cada cliente e o consumidor único)
            lock (_trava)
            {
                try
                {
                    File.AppendAllText(_caminho, registro + Environment.NewLine, Utf8);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    // O registro nunca pode derrubar o servidor
                    Console.Error.WriteLine("[protocolo] falha ao gravar o registro: " + ex.Message);
                }
            }
        }

        private static string Cortar(string texto, int maximo)
        {
            return texto.Length <= maximo ? texto : texto.Substring(0, maximo);
        }

        private static string Resumir(string campo)
        {
            if (campo.Length <= LimiteCampo)
                return campo;

            return campo.Substring(0, LimiteCampo) + "...(+" + (campo.Length - LimiteCampo) + ")";
        }
    }
}
