using Nucleo.interfaces;

namespace Testes
{
    public sealed class BarramentoEmMemoria : ICanalServidor
    {
        private readonly Dictionary<string, ClienteEmMemoria> _clientes = new();
        public event Action<string>? LinhaRecebida;

        public ICanalCliente CriarCliente()
        {
            var cliente = new ClienteEmMemoria(this);
            _clientes[cliente.IdSessao] = cliente;
            return cliente;
        }

        public void EnviarAoServidor(string linha) => LinhaRecebida?.Invoke(linha);

        // O Servidor chama este método para responder ou rotear mensagens/presença
        public void Enviar(string idSessao, string linha)
        {
            if (_clientes.TryGetValue(idSessao, out var cliente))
                cliente.ReceberDoServidor(linha);
        }

        public void Iniciar() { }
        public void Parar() => _clientes.Clear();

        private sealed class ClienteEmMemoria : ICanalCliente
        {
            private readonly BarramentoEmMemoria _barramento;
            public string IdSessao { get; } = Guid.NewGuid().ToString();
            public event Action<string>? LinhaRecebida;

            public ClienteEmMemoria(BarramentoEmMemoria barramento) => _barramento = barramento;

            public void Enviar(string linha) => _barramento.EnviarAoServidor(linha);
            public void ReceberDoServidor(string linha) => LinhaRecebida?.Invoke(linha);
            public void Iniciar() { }
            public void Parar() { }
        }
    }
}
