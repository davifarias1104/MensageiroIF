using System;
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
        public LoginComando(SessaoService sessao, IRepositorioDeUsuarios usuarios)
        {
            _sessao = sessao;
            _usuarios = usuarios;
        }

        public string Tipo => "LOGIN";
        public bool AutenticacaoNecessaria => false;

        public IReadOnlyList<string> Executar(Comando c, string apelido)
        {
            // Apelido
            if (c.Campos.Count != 1)
                throw new FormatoInvalidoException("'LOGIN' exige 1 campo.");

            var _apelido = c.Campos[0].Trim();

            if (!Usuario.EhValido(_apelido))
                throw new FormatoInvalidoException($"Apelido inválido: '{_apelido}'.");

            if (!_usuarios.Existe(_apelido))
                _usuarios.Salvar(new Usuario(_apelido));

            _sessao.Registrar(c.IdSessao, _apelido);

            return new[] { apelido };
        }
    }
}
