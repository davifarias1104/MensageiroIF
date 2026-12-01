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
        private readonly Roteador _roteador;
        private readonly AvisoService _avisos;
        public LoginComando(SessaoService sessao, IRepositorioDeUsuarios usuarios, Roteador roteador, AvisoService avisos)
        {
            _sessao = sessao;
            _usuarios = usuarios;
            _roteador = roteador;
            _avisos = avisos;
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

            // Apelido já conectado em outra sessão
            string sessaoDoApelido = _sessao.SessaoDe(novoApelido);
            if (sessaoDoApelido != null && sessaoDoApelido != comando.IdSessao)
                throw new ApelidoEmUsoException(novoApelido);

            // Mesma sessão tentando entrar de novo
            string apelidoDaSessao = _sessao.ApelidoDe(comando.IdSessao);
            if (apelidoDaSessao != null)
            {
                if (apelidoDaSessao.Equals(novoApelido, StringComparison.OrdinalIgnoreCase))
                    return new[] { apelidoDaSessao };

                throw new FormatoInvalidoException($"Esta sessão já está autenticada como '{apelidoDaSessao}'.");
            }

            if (!_usuarios.Existe(novoApelido))
                _usuarios.Salvar(new Usuario(novoApelido));

            _sessao.Registrar(comando.IdSessao, novoApelido);
            _roteador.Presenca(comando.IdSessao, novoApelido, online: true);
            _avisos.AvisarEntrada(comando.IdSessao, novoApelido);

            return new[] { novoApelido };
        }
    }
}
