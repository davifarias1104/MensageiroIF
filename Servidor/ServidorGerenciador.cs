using Nucleo.interfaces;
using Servicos.comandos;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace Servidor
{
    public sealed class ServidorGerenciador
    {
        private readonly ICanalServidor _canal;
        private readonly DespachanteDeComandos _despachante;
        private readonly BlockingCollection<string> _fila = new BlockingCollection<string>();
        private Task _consumidor;

        public ServidorGerenciador(ICanalServidor canal, DespachanteDeComandos despachante)
        {
            _canal = canal;
            _despachante = despachante;
        }

        public void Iniciar()
        {
            _canal.LinhaRecebida += linha => _fila.Add(linha);

            _consumidor = Task.Run(() =>
            {
                foreach (var linha in _fila.GetConsumingEnumerable())
                    _despachante.Processar(linha);
            });

            _canal.Iniciar();
        }

        public void Parar()
        {
            _canal.Parar();
            _fila.CompleteAdding();
            _consumidor?.Wait();
        }
    }
}
