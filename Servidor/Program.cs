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

            string raizCanal = Path.Combine(currentDir.FullName.ToString(), "Servidor\\mensageiro\\canal");
            string pastaDados = Path.Combine(currentDir.FullName.ToString(), "dados");

            RepositorioEmArquivo repositorio = new RepositorioEmArquivo(pastaDados);
            SessaoService sessoes = new SessaoService();

            // Registra no historico.txt toda linha recebida e enviada pelo canal
            RegistradorDeProtocolo registrador = new RegistradorDeProtocolo(Path.Combine(pastaDados, "historico.txt"));

            ICanalServidor canal = new CanalServidorRegistrado(new CanalServidorTcp(5000), registrador); // Canal TCP
            //ICanalServidor canal = new CanalServidorRegistrado(new CanalServidorArquivo(raizCanal), registrador);

            Roteador roteador = new Roteador(sessoes, canal);
            AvisoService avisos = new AvisoService(sessoes, roteador);
            ConversaService conversas = new ConversaService(repositorio);
            MensagemService mensagens = new MensagemService(repositorio, conversas, roteador);

            DespachanteDeComandos despachante = new DespachanteDeComandos(sessoes, canal, new IManipuladorComando[]
            {
                new LoginComando(sessoes, repositorio, roteador, avisos),
                new SairComando(sessoes, roteador, avisos),
                new StatusComando(sessoes),
                new EnviarComando(mensagens),
                new ArquivoComando(mensagens, pastaDados),
                new BaixarComando(pastaDados),
                new ConversasComando(repositorio),
                new ContatosComando(repositorio),
                new HistoricoComando(repositorio, repositorio)
            });

            ServidorGerenciador servidor = new ServidorGerenciador(canal, despachante);
            servidor.Iniciar();
            registrador.Evento("servidor iniciado");

            Console.WriteLine("Servidor ativo. Pressione Enter para encerrar.");
            Console.ReadLine();

            servidor.Parar();
            registrador.Evento("servidor encerrado");
        }
    }
}
