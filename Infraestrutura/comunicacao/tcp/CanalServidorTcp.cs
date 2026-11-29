using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Nucleo.interfaces;
using System.Net.Sockets;
using System.Net;

namespace Infraestrutura.comunicacao.tcp
{
    public class CanalServidorTcp : ICanalServidor
    {
        private readonly int _porta;
        private readonly ConcurrentDictionary<string, StreamWriter> _clientes = new ConcurrentDictionary<string, StreamWriter>();
        private TcpListener _listener;
        private CancellationTokenSource _cts;

        public event Action<string> LinhaRecebida;

        public CanalServidorTcp(int porta)
        {
            _porta = porta;
        }

        public void Iniciar()
        {
            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, _porta);
            _listener.Start();

            _ = Task.Run(() => AceitarConexoesAsync(_cts.Token));
        }

        private async Task AceitarConexoesAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested && _listener != null)
            {
                try
                {
                    var tcpClient = await Task.Factory.FromAsync(
                        _listener.BeginAcceptTcpClient, _listener.EndAcceptTcpClient, null
                    ).ConfigureAwait(false);
                    _ = Task.Run(() => AtenderClienteAsync(tcpClient, ct), ct);
                }
                catch (OperationCanceledException) { break; }
                catch (ObjectDisposedException) { break; }
            }
        }

        private async Task AtenderClienteAsync(TcpClient tcpClient, CancellationToken ct)
        {
            string idSessaoVinculada = null;
            var utf8SemBom = new UTF8Encoding(false);
            bool sair = false;

            using (tcpClient)
            using (var stream = tcpClient.GetStream())
            using (var leitor = new StreamReader(stream, utf8SemBom))
            using (var escritor = new StreamWriter(stream, utf8SemBom) { AutoFlush = true })
            {
                try
                {
                    while (!ct.IsCancellationRequested)
                    {
                        var linha = await leitor.ReadLineAsync();
                        if (linha is null) break; // Cliente desconectou

                        if (linha.Contains("|SAIR|"))
                            sair = true;

                        // Extrai o IdSessao do cabeçalho (MSG1|<IdSessao>|...) para registrar o socket
                        var partes = linha.Split('|');
                        if (partes.Length >= 2 && Guid.TryParse(partes[1], out _))
                        {
                            idSessaoVinculada = partes[1];
                            _clientes[idSessaoVinculada] = escritor;
                        }

                        LinhaRecebida?.Invoke(linha);
                    }
                }
                catch (IOException) { }
                finally
                {
                    if (idSessaoVinculada != null)
                    {
                        _clientes.TryRemove(idSessaoVinculada, out _);
                        if (!sair)
                            LinhaRecebida?.Invoke($"MSG1|{idSessaoVinculada}|SAIR|0");
                    }
                }
            }
        }

        public void Enviar(string idSessao, string linha)
        {
            if (!_clientes.TryGetValue(idSessao, out var escritor))
                return; // Cliente desconectado (mensagem já ficou salva no histórico)

            lock (escritor)
            {
                try
                {
                    escritor.WriteLine(linha);
                }
                catch (IOException)
                {
                    _clientes.TryRemove(idSessao, out _);
                }
            }
        }

        public void Parar()
        {
            _cts?.Cancel();
            _listener?.Stop();
            _clientes.Clear();
        }
    }
}
