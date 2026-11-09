using Cliente.forms;
using Cliente.servicos;
using Nucleo.interfaces;
using Infraestrutura.comunicacao;

namespace Cliente
{
    internal class Program
    {

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new LoginForm());
        }
    }
}
