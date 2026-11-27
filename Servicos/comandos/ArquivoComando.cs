using Nucleo.excecoes;
using Nucleo.protocolo;
using System;
using System.Collections.Generic;
using System.IO;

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
            if (comando.Campos.Count != 4)
                throw new FormatoInvalidoException("'ARQUIVO' exige 4 campos.");
            
            var destinatario = comando.Campos[0];
            var legenda = string.IsNullOrWhiteSpace(comando.Campos[1]) ? $"[Arquivo: {comando.Campos[2]}]" : comando.Campos[1];
            var nomeArquivo = comando.Campos[2];
            var base64 = comando.Campos[3];

            if (string.IsNullOrWhiteSpace(nomeArquivo) || Path.GetFileName(nomeArquivo) != nomeArquivo)
                throw new FormatoInvalidoException("Nome de arquivo inválido.");

            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(base64);
            }
            catch
            {
                throw new FormatoInvalidoException("Conteúdo de arquivo inválido.");
            }

            var nomeUnico = $"{Guid.NewGuid():N}_{nomeArquivo}";
            File.WriteAllBytes(Path.Combine(_pastaArquivos, nomeUnico), bytes);

            var mensagem = _mensagens.Enviar(
                autor: apelido,
                destinatario: destinatario,
                tipo: "ARQUIVO",
                texto: legenda,
                nomeArquivo: nomeUnico);

            return new[] { mensagem.DataHora.ToString("O"), nomeUnico };
        }
    }
}
