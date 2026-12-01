using System;
using Nucleo.interfaces;

namespace Infraestrutura.comunicacao
{
    // Decorator: envolve qualquer ICanalServidor (arquivo ou TCP) e registra todo o tráfego.
    // O restante do sistema continua falando apenas com a interface.
    public sealed class CanalServidorRegistrado : ICanalServidor
    {
        private readonly ICanalServidor _interno;
        private readonly RegistradorDeProtocolo _registrador;

        public event Action<string> LinhaRecebida;

        public CanalServidorRegistrado(ICanalServidor interno, RegistradorDeProtocolo registrador)
        {
            _interno = interno;
            _registrador = registrador;
            _interno.LinhaRecebida += AoReceber;
        }

        private void AoReceber(string linha)
        {
            _registrador.Registrar("RECEBIDO", linha);
            LinhaRecebida?.Invoke(linha);
        }

        // Registra a tentativa de envio, mesmo que o destinatário já tenha desconectado
        public void Enviar(string idSessao, string linha)
        {
            _registrador.Registrar("ENVIADO", linha);
            _interno.Enviar(idSessao, linha);
        }

        public void Iniciar() => _interno.Iniciar();
        public void Parar() => _interno.Parar();
    }
}
