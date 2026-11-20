using System;
using System.IO;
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
            DirectoryInfo currentDir = new DirectoryInfo(AppContext.BaseDirectory);

            // Sobe a árvore de pastas até achar a pasta raiz do projeto
            while (currentDir != null && currentDir.GetFiles("MensageiroIF.sln").Length == 0)
            {
                currentDir = currentDir.Parent;
            }

            string raizCanal = Path.Combine(currentDir.FullName.ToString(), "Servidor\\mensageiro\\canal");
            string pastaDados = Path.Combine(currentDir.FullName.ToString(), "dados");

            RepositorioEmArquivo repositorio = new RepositorioEmArquivo(pastaDados);
            SessaoService sessoes = new SessaoService();

            //ICanalServidor canal = new CanalServidorTcp(1234); // canal TCP
            ICanalServidor canal = new CanalServidorArquivo(raizCanal);

            Roteador roteador = new Roteador(sessoes, canal);
            ConversaService conversas = new ConversaService(repositorio);
            MensagemService mensagens = new MensagemService(repositorio, conversas, roteador);

            DespachanteDeComandos despachante = new DespachanteDeComandos(sessoes, canal, new IManipuladorComando[]
            {
                new LoginComando(sessoes, repositorio),
                new EnviarComando(mensagens),
                new ContatosComando(repositorio),
                new HistoricoComando(repositorio, mensagens)

                // new SairComando(...), ...
                // Adicionar novas classes de comando.
            });

            ServidorGerenciador servidor = new ServidorGerenciador(canal, despachante);
            servidor.Iniciar();

            Console.WriteLine("Servidor ativo. Pressione Enter para encerrar.");
            Console.ReadLine();

            servidor.Parar();
        }
    }
}
