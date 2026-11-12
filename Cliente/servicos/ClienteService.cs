using Nucleo.entidades;
using Nucleo.excecoes;
using Nucleo.interfaces;
using Nucleo.protocolo;
using System.Collections.Concurrent;
using System.Globalization;

namespace Cliente.servicos
{
    public sealed class ErroDoServidorException(string codigo, string mensagem) : Exception(mensagem)
    {
        public string Codigo { get; } = codigo;
    }

    public sealed class ClienteService
    {
        private readonly ICanalCliente _canal;
        private readonly ConcurrentDictionary<string, TaskCompletionSource<Comando>> _pendentes = new ConcurrentDictionary<string, TaskCompletionSource<Comando>>();
        private int _proximoId;

        public event Action<Mensagem> MensagemRecebida;

        public ClienteService(ICanalCliente canal)
        {
            _canal = canal;
            _canal.LinhaRecebida += AoReceberLinha;
        }

        public async Task<DateTime> EnviarAsync(string destinatario, string texto, string nomeArquivo = null)
        {
            var tipo = nomeArquivo == null ? "TEXTO" : "ARQUIVO";
            var resposta = await EnviarPedidoAsync("ENVIAR", destinatario, tipo, texto, nomeArquivo ?? "");

            return DateTime.Parse(resposta.Campos[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
        }

        public async Task<Comando> EntrarAsync(string apelido)
        {
            var resposta = await EnviarPedidoAsync("LOGIN", apelido);
            return resposta;
        }

        private async Task<Comando> EnviarPedidoAsync(string tipo, params string[] campos)
        {
            var idReq = Interlocked.Increment(ref _proximoId).ToString();
            var tcs = new TaskCompletionSource<Comando> (TaskCreationOptions.RunContinuationsAsynchronously);
            _pendentes[idReq] = tcs;

            try
            {
                _canal.Enviar(ProtocoloSerializador.Serializar(_canal.IdSessao, tipo, idReq, campos));
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

                using var _ = cts.Token.Register(() => tcs.TrySetException(new TimeoutException("Servidor não respondeu.")));
               
                var resposta = await tcs.Task;
                if (resposta.Tipo == "ERRO")
                    throw new ErroDoServidorException(resposta.Campos[0], resposta.Campos[1]);

                return resposta;
            }
            finally
            {
                _pendentes.TryRemove(idReq, out _);
            }
        }

        private void AoReceberLinha(string linha)
        {
            try
            {
                var cmd = ProtocoloParser.Interpretar(linha);

                switch (cmd.Tipo)
                {
                    case "OK":
                    case "ERRO":
                        if (!string.IsNullOrEmpty(cmd.IdReq) && _pendentes.TryGetValue(cmd.IdReq, out var tcs))
                            tcs.TrySetResult(cmd);
                        break;

                    case "MENSAGEM":
                        MensagemRecebida?.Invoke(ProtocoloParser.InterpretarMensagem(cmd.Campos));
                        break;
                }
            }
            catch (FormatoInvalidoException)
            {
                
            }
        }
    }
}
