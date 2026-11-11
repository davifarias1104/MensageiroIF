using System;
using Infraestrutura.comunicacao;
using Infraestrutura.persistencia;
using Nucleo.interfaces;
using Servicos;
using Servicos.comandos;

namespace Servidor
{
    internal sealed class Program
    {
        private static void Main(string[] args)
        {
            var raizCanal = args.Length > 0 ? args[0] : @"\\servidor\mensageiro\canal";
            var pastaDados = args.Length > 1 ? args[1] : "dados";

            var repositorio = new RepositorioEmArquivo(pastaDados);
            var sessoes = new SessaoService();

            // ICanalServidor canal = new CanalServidorTcp(1234); // canal TCP
            ICanalServidor canal = new CanalServidorArquivo(raizCanal);

            var roteador = new Roteador(sessoes, canal);
            var conversas = new ConversaService(repositorio);
            var mensagens = new MensagemService(repositorio, conversas, roteador);

            var despachante = new DespachanteDeComandos(sessoes, canal, new IManipuladorComando[]
            {
                new EnviarComando(mensagens),
                // new EntrarComando(...), new SairComando(...), new ContatosComando(...), ...
                // Adicionar novas classes de comando.
            });

            var servidor = new ServidorGerenciador(canal, despachante);
            servidor.Iniciar();

            Console.WriteLine("Servidor ativo. Pressione Enter para encerrar.");
            Console.ReadLine();

            servidor.Parar();
        }
    }
}
