using Nucleo.entidades;
using Nucleo.interfaces;

namespace Servicos
{
    public sealed class ConversaService
    {
        private readonly IRepositorioDeMensagens _mensagens;
        public ConversaService(IRepositorioDeMensagens mensagens) => _mensagens = mensagens;

        public void Registrar(Mensagem mensagem)
        {
            var conversa = new Conversa(mensagem.Remetente, mensagem.Destinatario);
            _mensagens.Salvar(conversa, mensagem);
        }
    }
}
