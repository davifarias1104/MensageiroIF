using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Nucleo.interfaces;

namespace Infraestrutura.comunicacao.tcp
{
    public sealed class CanalClienteTcp : ICanalCliente
    {
        private readonly string _host;
        private readonly int _porta;
        private TcpClient _cliente;
        private StreamWriter _escritor;
        private CancellationTokenSource _cts;

        public string IdSessao { get; } = Guid.NewGuid().ToString();
        public event Action<string> LinhaRecebida;

        public CanalClienteTcp(string host, int porta)
        {
            _host = host;
            _porta = porta;
        }

        public void Iniciar()
        {
            _cts = new CancellationTokenSource();
            _cliente = new TcpClient();
            _cliente.Connect(_host, _porta);

            var stream = _cliente.GetStream();
            var utf8SemBom = new UTF8Encoding(false);
            _escritor = new StreamWriter(stream, utf8SemBom) { AutoFlush = true };

            // Escuta continuamente as linhas enviadas pelo servidor
            _ = Task.Run(() => EscutarAsync(stream, utf8SemBom, _cts.Token));
        }

        public void Enviar(string linha)
        {
            if (_escritor is null)
                throw new InvalidOperationException("Canal TCP não iniciado.");

            lock (_escritor)
            {
                _escritor.WriteLine(linha);
            }
        }

        private async Task EscutarAsync(NetworkStream stream, Encoding encoding, CancellationToken ct)
        {
            StreamReader leitor = null;
            try
            {
                leitor = new StreamReader(stream, encoding);
                while (!ct.IsCancellationRequested)
                {
                    var linha = await leitor.ReadLineAsync();
                    if (linha is null)
                        break; // Servidor fechou a conexão

                    if (!string.IsNullOrWhiteSpace(linha))
                        LinhaRecebida?.Invoke(linha);
                }
            }
            catch (OperationCanceledException) { }
            catch (IOException) { }
            finally
            {
                if (leitor != null)
                    leitor.Dispose();
            }
        }

        public void Parar()
        {
            _cts?.Cancel();
            _escritor?.Dispose();
            _cliente?.Dispose();
        }
    }
}
