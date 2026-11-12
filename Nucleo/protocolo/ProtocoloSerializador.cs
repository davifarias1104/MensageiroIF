using Nucleo.entidades;
using System;
using System.Linq;

namespace Nucleo.protocolo {

    public static class ProtocoloSerializador
    {
        public const string Versao = "MSG1";

        public static string Serializar(string idSessao, string tipo, string idReq, params string[] campos)
        {
            var itens = new[] { Versao, idSessao, tipo, idReq }.Concat(campos ?? Array.Empty<string>());

            return string.Join("|", itens.Select(Escapar));
        }

        public static string[] Campos(Mensagem m) => new[]
        {
            m.Tipo.ToString().ToUpperInvariant(),
            m.Remetente ?? "",
            m.Destinatario ?? "",
            m.DataHora.ToString("O"),
            m.Conteudo ?? "",
            m.NomeArquivo ?? ""
        };

        public static string SerializarMensagem(Mensagem m) => Serializar(Guid.Empty.ToString(), "MENSAGEM", "0", Campos(m));

        private static string Escapar(string s)
        {
            if (string.IsNullOrEmpty(s))
                return string.Empty;

            return s.Replace("\\", "\\\\")
                    .Replace("|", "\\|")
                    .Replace("\r", "")
                    .Replace("\n", "\\n");
        }
    }
}