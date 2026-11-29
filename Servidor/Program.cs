using System;
using System.IO;
using Infraestrutura.comunicacao;
using Infraestrutura.comunicacao.tcp;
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
            DirectoryInfo currentDir = new DirectoryInfo(AppContext.BaseDirectory);

            // Sobe a árvore de pastas até achar a pasta raiz do projeto
            while (currentDir != null && currentDir.GetFiles("MensageiroIF.sln").Length == 0)
            {
                currentDir = currentDir.Parent;
            }

            var raizCanal = Path.Combine(currentDir.FullName.ToString(), "Servidor\\mensageiro\\canal");
            var pastaDados = Path.Combine(currentDir.FullName.ToString(), "dados");

            var repositorio = new RepositorioEmArquivo(pastaDados);
            var sessoes = new SessaoService();

            ICanalServidor canal = new CanalServidorTcp(5000); // Canal TCP
            //ICanalServidor canal = new CanalServidorArquivo(raizCanal);

            var roteador = new Roteador(sessoes, canal);
            var conversas = new ConversaService(repositorio);
            var mensagens = new MensagemService(repositorio, conversas, roteador);

            var despachante = new DespachanteDeComandos(sessoes, canal, new IManipuladorComando[]
            {
                new LoginComando(sessoes, repositorio),
                new SairComando(sessoes),
                new StatusComando(sessoes),
                new EnviarComando(mensagens),
                new ArquivoComando(mensagens, pastaDados),
                new BaixarComando(pastaDados),
                new ContatosComando(repositorio),
                new HistoricoComando(repositorio, repositorio)
            });

            var servidor = new ServidorGerenciador(canal, despachante);
            servidor.Iniciar();

            Console.WriteLine("Servidor ativo. Pressione Enter para encerrar.");
            Console.ReadLine();

            servidor.Parar();
        }
    }
}
