using System.Collections.Generic;
using Nucleo.entidades;
using Nucleo.excecoes;
using Nucleo.interfaces;
using Nucleo.protocolo;

namespace Servicos.comandos
{
    public sealed class LoginComando : IManipuladorComando
    {
        private readonly SessaoService _sessao;
        private readonly IRepositorioDeUsuarios _usuarios;
        private readonly Roteador _roteador;
        public LoginComando(SessaoService sessao, IRepositorioDeUsuarios usuarios, Roteador roteador)
        {
            _sessao = sessao;
            _usuarios = usuarios;
            _roteador = roteador;
        }

        public string Tipo => "LOGIN";
        public bool AutenticacaoNecessaria => false;

        public IReadOnlyList<string> Executar(Comando comando, string apelidoAtual)
        {
            if (comando.Campos.Count != 1 || string.IsNullOrWhiteSpace(comando.Campos[0]))
                throw new FormatoInvalidoException("'LOGIN' exige 1 campo.");

            string novoApelido = comando.Campos[0].Trim();

            if (!Usuario.EhValido(novoApelido))
                throw new FormatoInvalidoException("Apelido inválido.");

            if (!_usuarios.Existe(novoApelido))
                _usuarios.Salvar(new Usuario(novoApelido));

            _sessao.Registrar(comando.IdSessao, novoApelido);
            _roteador.Presenca(comando.IdSessao, novoApelido, online: true);

            return new[] { novoApelido };
        }
    }
}
