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

        public IReadOnlyList<string> Executar(Comando comando, string apelido)
        {
            // Apelido
            if (comando.Campos.Count != 1)
                throw new FormatoInvalidoException("'LOGIN' exige 1 campo.");

            var _apelido = comando.Campos[0].Trim();

            if (!Usuario.EhValido(_apelido))
                throw new FormatoInvalidoException($"Apelido inválido: '{_apelido}'.");

            if (!_usuarios.Existe(_apelido))
                _usuarios.Salvar(new Usuario(_apelido));

            _sessao.Registrar(comando.IdSessao, _apelido);

            _roteador.Presenca(comando.IdSessao, apelido, online: true);

            return new[] { apelido };
        }
    }
}
