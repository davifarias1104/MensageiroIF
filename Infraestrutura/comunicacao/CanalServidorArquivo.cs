using Nucleo.interfaces;
using System;
using System.IO;
using System.Threading;

namespace Infraestrutura.comunicacao
{

    public sealed class CanalServidorArquivo : ICanalServidor
    {
        private readonly string _entrada;
        private readonly string _saida;
        private Timer _timer;
        private int _lendo;
        public event Action<string> LinhaRecebida;

        public CanalServidorArquivo(string raiz)
        {
            _entrada = Path.Combine(raiz, "entrada");
            _saida = Path.Combine(raiz, "saida");
        }

        public void Iniciar()
        {
            Directory.CreateDirectory(_entrada);
            Directory.CreateDirectory(_saida);

            _timer = new Timer(_ => Ler(), null, 0, 300);
        }

        public void Parar()
        {
            _timer?.Dispose();
            _timer = null;

            try
            {
                // Remove as pastas de resposta de cada sessão
                foreach (string pasta in Directory.GetDirectories(_saida))
                    Directory.Delete(pasta, true);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private void Ler()
        {
            if (Interlocked.Exchange(ref _lendo, 1) == 1) return;
            try
            {
                LeitorDePasta.LerPendentes(_entrada, l => LinhaRecebida?.Invoke(l));
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[canal] {ex.Message}");
            }
            finally { Interlocked.Exchange(ref _lendo, 0); }
        }

        public void Enviar(string idSessao, string linha)
        {
            if (!Guid.TryParse(idSessao, out _))
                throw new ArgumentException("Sessão inválida.", nameof(idSessao));

            EscritorAtomico.Gravar(Path.Combine(_saida, idSessao), linha);
        }
    }
}