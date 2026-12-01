using Nucleo.interfaces;
using System;
using System.IO;
using System.Threading;

namespace Infraestrutura.comunicacao
{
    public sealed class CanalClienteArquivo : ICanalCliente
    {
        private readonly string _entrada;
        private readonly string _saida;
        private Timer _timer;
        private int _lendo;

        // Gera um identificador unico GUID usado em banco de dados
        public string IdSessao { get; } = Guid.NewGuid().ToString();

        // Mecanismo de aviso ao executar evento (como os Signals da Godot)
        public event Action<string> LinhaRecebida;

        public CanalClienteArquivo(string raiz)
        {
            _entrada = Path.Combine(raiz, "entrada");
            _saida = Path.Combine(raiz, "saida", IdSessao);
        }

        public void Iniciar()
        {
            Directory.CreateDirectory(_saida);

            // Cria e inicia um temporizador que executa o metodo Ler a cada 300 milisegundos
            _timer = new Timer(_ => Ler(), null, 0, 300);
        }

        public void Parar() => _timer?.Dispose();

        // Pede para o EscritorAtomico salvar a string em um arquivo .msg
        public void Enviar(string linha) => EscritorAtomico.Gravar(_entrada, linha);

        private void Ler()
        {
            // (Interlocked.Exchange(ref variavel, valor)
            // Faz uma troca do valor da variavel e retorna seu valor antigo, evitando condicoes
            // onde multiplas threads tentam ler e modificar a variavel ao mesmo tempo

            // Checa se o timer "_lendo" já está rodando
            if (Interlocked.Exchange(ref _lendo, 1) == 1)
                return;

            try
            {
                // A cada linha encontrada no "LerPendentes" dispara o evento "LinhaRecebida" (passando a linha)
                LeitorDePasta.LerPendentes(_saida, l => LinhaRecebida?.Invoke(l));
            }
            finally
            {
                // Mesmo com erro na leitura muda o valor da variavel
                Interlocked.Exchange(ref _lendo, 0);
            }
        }
    }
}
