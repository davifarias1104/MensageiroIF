using Nucleo.entidades;
using Nucleo.interfaces;
using Nucleo.protocolo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Infraestrutura.persistencia
{
    public sealed class RepositorioEmArquivo : IRepositorioDeUsuarios, IRepositorioDeMensagens
    {
        private static readonly UTF8Encoding UTF8 = new UTF8Encoding(false);
        private readonly string _arquivoUsuarios;
        private readonly string _pastaConversas;
        private readonly HashSet<string> _usuarios = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public RepositorioEmArquivo(string pastaDados)
        {
            _pastaConversas = Path.Combine(pastaDados, "conversas");
            Directory.CreateDirectory(_pastaConversas);

            _arquivoUsuarios = Path.Combine(pastaDados, "usuarios.txt");

            if (!File.Exists(_arquivoUsuarios))
                File.WriteAllText(_arquivoUsuarios, string.Empty, UTF8);

            foreach (string apelido in File.ReadAllLines(_arquivoUsuarios, UTF8))
                if (Usuario.EhValido(apelido.Trim()) && !string.IsNullOrWhiteSpace(apelido.Trim()))
                    _usuarios.Add(apelido);
        }

        public bool Existe(string apelido) => _usuarios.Contains(apelido);

        public void Salvar(Usuario usuario)
        {
            if (_usuarios.Add(usuario.Apelido))
                File.AppendAllText(_arquivoUsuarios, usuario.Apelido + Environment.NewLine, UTF8);
        }

        public void Salvar(Conversa conversa, Mensagem mensagem)
        {
            var caminho = Path.Combine(_pastaConversas, conversa.Chave + ".txt");
            File.AppendAllText(caminho, ProtocoloSerializador.SerializarMensagem(mensagem) + Environment.NewLine, UTF8);
        }

        public IReadOnlyList<string> ListarTodos()
        {
            List<string> lista = new List<string>();
            foreach (string usuario in _usuarios)
            {
                lista.Add(usuario);
            }
            return lista;
        }

        public IReadOnlyList<Mensagem> ObterHistorico(Conversa conversa)
        {
            var caminho = Path.Combine(_pastaConversas, conversa.Chave + ".txt");
            List<Mensagem> mensagens = new List<Mensagem>();

            try
            {
                foreach (string linha in File.ReadAllLines(caminho, UTF8))
                    if (!string.IsNullOrWhiteSpace(linha))
                        mensagens.Add(ProtocoloParser.InterpretarMensagem(ProtocoloParser.Interpretar(linha).Campos));
            } catch { }

            return mensagens;
        }
    }
}
