using Nucleo.entidades;
using Nucleo.interfaces;
using Nucleo.protocolo;
using Servicos;

namespace Servicos
{
    public sealed class Roteador
    {
        private readonly SessaoService _sessoes;
        private readonly ICanalServidor _canal;

        public Roteador(SessaoService sessoes, ICanalServidor canal)
        {
            _sessoes = sessoes;
            _canal = canal;
        }

        public bool Entregar(Mensagem mensagem)
        {
            var sessao = _sessoes.SessaoDe(mensagem.Destinatario);
            if (sessao is null) return false;

            var linha = ProtocoloSerializador.Serializar(sessao, "MENSAGEM", "0", ProtocoloSerializador.Campos(mensagem));
            _canal.Enviar(sessao, linha);
            return true;
        }

        public void Presenca(string idSessaoOrigem, string apelido, bool online)
        {
            var estado = online ? "ONLINE" : "OFFLINE";

            foreach (var sessaoDestino in _sessoes.TodasExceto(idSessaoOrigem))
            {
                var linha = ProtocoloSerializador.Serializar(
                    sessaoDestino,
                    "PRESENCA",
                    "0",
                    apelido,
                    estado);

                _canal.Enviar(sessaoDestino, linha);
            }
        }
    }
}