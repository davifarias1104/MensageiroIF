using System;
using Nucleo.entidades;

namespace Servicos
{
    // Gera os avisos do sistema (entrada e saída) e os entrega a quem está on-line.
    // Avisos não pertencem a uma conversa entre duas pessoas: são entregues, mas não gravados no histórico.
    public sealed class AvisoService
    {
        private readonly SessaoService _sessoes;
        private readonly Roteador _roteador;

        public AvisoService(SessaoService sessoes, Roteador roteador)
        {
            _sessoes = sessoes;
            _roteador = roteador;
        }

        public void AvisarEntrada(string idSessaoOrigem, string apelido)
        {
            Difundir(idSessaoOrigem, apelido + " entrou no sistema.");
        }

        public void AvisarSaida(string idSessaoOrigem, string apelido)
        {
            Difundir(idSessaoOrigem, apelido + " saiu do sistema.");
        }

        private void Difundir(string idSessaoOrigem, string texto)
        {
            DateTime agora = DateTime.UtcNow;

            foreach (string idSessao in _sessoes.TodasExceto(idSessaoOrigem))
            {
                string destinatario = _sessoes.ApelidoDe(idSessao);
                if (destinatario == null)
                    continue;

                _roteador.Entregar(new MensagemSistema(destinatario, agora, texto));
            }
        }
    }
}
