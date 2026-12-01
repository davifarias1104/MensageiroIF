using Nucleo.entidades;
using Nucleo.excecoes;
using Nucleo.interfaces;
using Nucleo.protocolo;
using System.Collections.Concurrent;

namespace Cliente.servicos
{
    // Erro devolvido pelo servidor (comando ERRO), com código e descrição
    public sealed class ErroDoServidorException(string codigo, string mensagem) : Exception(mensagem)
    {
        public string Codigo { get; } = codigo;
    }

    public sealed class ClienteService
    {
        private readonly ICanalCliente _canal;
        private readonly ConcurrentDictionary<string, TaskCompletionSource<Comando>> _pendentes = new ConcurrentDictionary<string, TaskCompletionSource<Comando>>();
        private int _proximoId;

        public event Action<string, bool> PresencaAlterada;
        public event Action<Mensagem> MensagemRecebida;

        public ClienteService(ICanalCliente canal)
        {
            _canal = canal;

            // Quando o canal ler uma linha do .msg dispara o metodo
            _canal.LinhaRecebida += AoReceberLinha;
        }

        // Metodo generico para facilitar o uso do PedidoAsync
        public async Task<T> PedidoAsync<T>(Func<Comando, T> conversor, string tipo, params string[] campos)
        {
            var resposta = await PedidoAsync(tipo, campos);

            return conversor(resposta);
        }

        private async Task<Comando> PedidoAsync(string tipo, params string[] campos)
        {
            // Gera um numero sequencial ("1", "2", "3", ...)
            var idReq = Interlocked.Increment(ref _proximoId).ToString();

            // Usado para saber quando o comando fica pronto
            var tcs = new TaskCompletionSource<Comando>(TaskCreationOptions.RunContinuationsAsynchronously);

            // Salva no _pendentes: ID = comando
            _pendentes[idReq] = tcs;

            try
            {
                // Manda os dados para o serializador que transforma em uma string para ser salva no .msg
                _canal.Enviar(ProtocoloSerializador.Serializar(_canal.IdSessao, tipo, idReq, campos));

                // Configura um cts de 10 segundos para caso o servidor não responda
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                using var _ = cts.Token.Register(() => tcs.TrySetException(new TimeoutException("Servidor não respondeu.")));

                // Espera
                Comando resposta = await tcs.Task;

                if (resposta.Tipo == "ERRO")
                    throw new ErroDoServidorException(resposta.Campos[0], resposta.Campos[1]);

                return resposta;
            }
            finally
            {
                // Tira do pendentes (tanto em erro quanto em sucesso)
                _pendentes.TryRemove(idReq, out _);
            }
        }

        private void AoReceberLinha(string linha)
        {
            try
            {
                // Interpreta a linha e devolve um comando
                var cmd = ProtocoloParser.Interpretar(linha);

                // Decide o que fazer
                switch (cmd.Tipo)
                {
                    case "OK":
                    case "ERRO":
                        // Tanto Ok quanto Erro faz isso:

                        // Ve se IdReq e vazio e busca ele no dicionario de pendentes
                        if (!string.IsNullOrEmpty(cmd.IdReq) && _pendentes.TryGetValue(cmd.IdReq, out var tcs))
                            tcs.TrySetResult(cmd); // Envia o resultado para o tcs esperando
                        break;

                    case "MENSAGEM":
                        // Interpreta a mensagem no ProtocoloParser e dispara o evento MensagemRecebida para atualizar a tela
                        MensagemRecebida?.Invoke(ProtocoloParser.InterpretarMensagem(cmd.Campos));
                        break;

                    case "PRESENCA":
                        if (cmd.Campos.Count >= 2)
                        {
                            string apelidoContato = cmd.Campos[0];
                            bool estaOnline = cmd.Campos[1].Equals("ONLINE", StringComparison.OrdinalIgnoreCase);
                            PresencaAlterada?.Invoke(apelidoContato, estaOnline);
                        }
                        break;
                }
            }
            catch (FormatoInvalidoException)
            {
                // Linha inválida vinda do servidor: ignorada
            }
        }
    }
}
