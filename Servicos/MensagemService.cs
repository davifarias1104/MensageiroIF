using Nucleo.entidades;
using Nucleo.excecoes;
using Nucleo.interfaces;
using System;
using System.IO;

namespace Servicos {
    public sealed class MensagemService
    {
        public const int MaxTexto = 1000;
        private readonly IRepositorioDeUsuarios _usuarios;
        private readonly ConversaService _conversas;
        private readonly Roteador _roteador;

        public MensagemService(IRepositorioDeUsuarios usuarios, ConversaService conversas, Roteador roteador)
        {
            _usuarios = usuarios;
            _conversas = conversas;
            _roteador = roteador;
        }

        public Mensagem Enviar(string autor, string destinatario, string tipo, string texto, string nomeArquivo)
        {
            if (!Usuario.EhValido(destinatario))
                throw new FormatoInvalidoException("Apelido do destinatário inválido.");

            if (string.IsNullOrWhiteSpace(texto) || texto.Length > MaxTexto)
                    throw new FormatoInvalidoException($"O texto deve ter de 1 a { MaxTexto } caracteres.");

            if (tipo != "TEXTO" && tipo != "ARQUIVO")
                    throw new FormatoInvalidoException("Tipo de mensagem inválido.");

            if (tipo == "ARQUIVO" && (string.IsNullOrWhiteSpace(nomeArquivo) || Path.GetFileName(nomeArquivo) != nomeArquivo))
                throw new FormatoInvalidoException("Nome de arquivo inválido.");

            if (!_usuarios.Existe(destinatario))
                throw new UsuarioInexistenteException(destinatario);

            var agora = DateTime.UtcNow;
            Mensagem mensagem;

            if (tipo == "TEXTO")
            {
                mensagem = new MensagemTexto(autor, destinatario, agora, texto);
            }
            else
            {
                mensagem = new MensagemArquivo(autor, destinatario, agora, texto, nomeArquivo);
            }

            _conversas.Registrar(mensagem);
            _roteador.Entregar(mensagem);

            return mensagem;
        }
    }
}