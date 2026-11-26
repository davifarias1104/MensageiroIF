using Nucleo.protocolo;
using System.Collections.Generic;

namespace Servicos.comandos
{
    public sealed class ArquivoComando : IManipuladorComando
    {
        private readonly MensagemService _mensagens;
    private readonly string _pastaArquivos;

    public ArquivoComando(MensagemService mensagens, string pastaDados)
    {
        _mensagens = mensagens;
        _pastaArquivos = Path.Combine(pastaDados, "arquivos");
        Directory.CreateDirectory(_pastaArquivos);
    }

        public string Tipo => "ARQUIVO";

        public bool AutenticacaoNecessaria => true;

        public IReadOnlyList<string> Executar(Comando comando, string apelido)
        {
            if (c.Campos.Count != 4)
            throw new FormatoInvalidoException("ENVIAR_ARQUIVO exige 4 campos.");

        var destinatario = c.Campos[0];
        var legenda = string.IsNullOrWhiteSpace(c.Campos[1]) ? $"[Arquivo: {c.Campos[2]}]" : c.Campos[1];
        var nomeArquivo = c.Campos[2];
        var base64 = c.Campos[3];

        if (string.IsNullOrWhiteSpace(nomeArquivo) || Path.GetFileName(nomeArquivo) != nomeArquivo)
            throw new FormatoInvalidoException("Nome de arquivo inválido.");

        byte[] bytes;
        try { bytes = Convert.FromBase64String(base64); }
        catch { throw new FormatoInvalidoException("Conteúdo de arquivo inválido."); }

        var nomeUnico = $"{Guid.NewGuid():N}_{nomeArquivo}";
        File.WriteAllBytes(Path.Combine(_pastaArquivos, nomeUnico), bytes);

        var mensagem = _mensagens.Enviar(
            autor: apelido!,
            destinatario: destinatario,
            tipo: "ARQUIVO",
            texto: legenda,
            nomeArquivo: nomeUnico);

        return new[] { mensagem.DataHoraUtc.ToString("O"), nomeUnico };
        }
    }
}
