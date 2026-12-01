using Nucleo.entidades;
using Nucleo.excecoes;
using Nucleo.interfaces;
using Nucleo.protocolo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Infraestrutura.persistencia
{
    public sealed class RepositorioEmArquivo : IRepositorioDeUsuarios, IRepositorioDeMensagens, IRepositorioDeConversas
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
            {
                string limpo = apelido.Trim();
                if (Usuario.EhValido(limpo))
                    _usuarios.Add(limpo);
            }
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

            if (!File.Exists(caminho))
                return mensagens;

            foreach (string linha in File.ReadAllLines(caminho, UTF8))
            {
                if (string.IsNullOrWhiteSpace(linha))
                    continue;

                try
                {
                    mensagens.Add(ProtocoloParser.InterpretarMensagem(ProtocoloParser.Interpretar(linha).Campos));
                }
                catch (MensageiroException)
                {
                    // Uma linha corrompida não pode para o resto do histórico
                    Console.Error.WriteLine($"[historico] linha inválida ignorada em {conversa.Chave}");
                }
            }

            return mensagens;
        }

        public IReadOnlyList<string> ListarConversasDe(string apelido)
        {
            List<string> contatos = new List<string>();
            if (string.IsNullOrWhiteSpace(apelido))
                return contatos;

            foreach (string arquivo in Directory.EnumerateFiles(_pastaConversas, "*.txt"))
            {
                // O nome do arquivo é a Chave da conversa: "usuario1--usuario2"
                string[] partes = Path.GetFileNameWithoutExtension(arquivo).Split(new[] { "--" }, StringSplitOptions.None);
                if (partes.Length != 2)
                    continue;

                string outro = null;
                if (partes[0].Equals(apelido, StringComparison.OrdinalIgnoreCase))
                    outro = partes[1];
                else if (partes[1].Equals(apelido, StringComparison.OrdinalIgnoreCase))
                    outro = partes[0];

                if (outro == null)
                    continue;

                string original;
                contatos.Add(_usuarios.TryGetValue(outro, out original) ? original : outro);
            }

            contatos.Sort(StringComparer.OrdinalIgnoreCase);
            return contatos;
        }
    }
}
