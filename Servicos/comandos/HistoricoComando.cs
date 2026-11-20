using Nucleo.entidades;
using Nucleo.excecoes;
using Nucleo.interfaces;
using Nucleo.protocolo;
using System.Collections.Generic;

namespace Servicos.comandos
{
    public sealed class HistoricoComando : IManipuladorComando
    {
        private readonly IRepositorioDeMensagens _mesagens;
        private readonly IRepositorioDeUsuarios _usuarios;

        public HistoricoComando(IRepositorioDeMensagens mensagens, IRepositorioDeUsuarios usuarios)
        {
            _mesagens = mensagens;
            _usuarios = usuarios;
        }

        public string Tipo => "HISTORICO";

        public bool AutenticacaoNecessaria => true;

        public IReadOnlyList<string> Executar(Comando comando, string apelido)
        {
            if (comando.Campos.Count != 1)
                throw new FormatoInvalidoException("HISTORICO exige 1 campo (contato).");

            string contato = comando.Campos[0];

            if (!Usuario.EhValido(contato))
                throw new FormatoInvalidoException("Apelido do contato inválido.");

            if (!_usuarios.Existe(contato))
                throw new UsuarioInexistenteException(contato);

            Conversa conversa = new Conversa(apelido, contato);
            IReadOnlyList<Mensagem> historico = _mesagens.ObterHistorico(conversa);

            List<string> linhasSerializadas = new List<string>();

            foreach (Mensagem msg in historico)
            {
                linhasSerializadas.Add(ProtocoloSerializador.SerializarMensagem(msg));
            }

            return linhasSerializadas;
        }
    }
}
