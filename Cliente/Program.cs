using Cliente.forms;
using Cliente.servicos;
using Nucleo.interfaces;
using Infraestrutura.comunicacao;

namespace Cliente
{
    internal class Program
    {
        private static ICanalCliente canal;
        private static ClienteService cliente;

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            canal = new CanalClienteArquivo("C:\\Users\\User\\source\\repos\\davifarias1104\\MensageiroIF");

            cliente = new ClienteService(canal);

            Application.Run(new FormPrincipal(cliente, "Tkacz"));
        }
    }
}
