using Nucleo.interfaces;
using System;
using System.IO;
using System.Threading;

namespace Infraestrutura.comunicacao
{
    public sealed class CanalClienteArquivo : ICanalCliente
    {
        private readonly string _entrada;
        private readonly string _minhaSaida;
        private Timer _timer;
        private int _lendo;

        public string IdSessao { get; } = Guid.NewGuid().ToString();
        public event Action<string> LinhaRecebida;

        public CanalClienteArquivo(string raiz)
        {
            _entrada = Path.Combine(raiz, "entrada");
            _minhaSaida = Path.Combine(raiz, "saida", IdSessao);
        }

        public void Iniciar()
        {
            Directory.CreateDirectory(_minhaSaida);
            _timer = new Timer(_ => Ler(), null, 0, 300);
        }

        public void Parar() => _timer?.Dispose();

        public void Enviar(string linha) => EscritorAtomico.Gravar(_entrada, linha);

        private void Ler()
        {
            if (Interlocked.Exchange(ref _lendo, 1) == 1)
                return;

            try
            {
                LeitorDePasta.LerPendentes(_minhaSaida, l => LinhaRecebida?.Invoke(l));
            }
            finally
            {
                Interlocked.Exchange(ref _lendo, 0);
            }
        }
    }
}
