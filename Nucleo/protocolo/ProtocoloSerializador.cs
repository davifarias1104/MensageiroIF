using Nucleo.entidades;
using System;
using System.Linq;

namespace Nucleo.protocolo {

    public static class ProtocoloSerializador
    {
        public const string Versao = "MSG1";
        public static string Serializar(string idSessao, string tipo, string idReq, params string[] campos) => string.Join("|", new[] { Versao, idSessao, tipo, idReq }.Concat(campos).Select(Escapar));

        public static string[] Campos(Mensagem m) => new[]
        {
            m.Tipo.ToString().ToUpperInvariant(),
            m.Remetente,
            m.Destinatario,
            m.DataHora.ToString("O"),
            m.Conteudo,
            m.NomeArquivo ?? ""
        };

        public static string SerializarMensagem(Mensagem m) => Serializar(Guid.Empty.ToString(), "MENSAGEM", "0", Campos(m));
        private static string Escapar(string s) => s.Replace("\\", "\\\\").Replace("|", "\\|").Replace("\r", "").Replace("\n", "\\n");
    }
}