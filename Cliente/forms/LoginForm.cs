using System;
using System.Windows.Forms;
using Cliente.servicos;
using Infraestrutura.comunicacao;
using Nucleo.entidades;

namespace Cliente.forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnEntrar_Click(object sender, EventArgs e)
        {
            string apelido = txtApelido.Text.Trim();

            if (!Usuario.EhValido(apelido)) // Validação baseada na RegEx do arquivo
            {
                MessageBox.Show("Apelido deve ter 3 a 20 letras, números ou _.");
                return;
            }

            btnEntrar.Enabled = false;
            try
            {
                // Instancia o canal apontando para a pasta compartilhada do servidor
                string pastaRaiz = @"\\servidor\mensageiro\canal";
                var canal = new CanalClienteArquivo(pastaRaiz);
                var clienteService = new ClienteService(canal);

                canal.Iniciar(); // Inicia o Timer para escutar as respostas do servidor

                // Envia o comando de ENTRAR ao servidor
                // Como ClienteService expõe EnviarPedidoAsync de forma privada, 
                // idealmente ele deve expor um método específico para login semelhante ao EnviarAsync.
                var resposta = await clienteService.EnviarPedidoAsync("ENTRAR", apelido);

                if (resposta.Tipo == "OK")
                {
                    // Esconde o Login e abre o formulário Principal
                    this.Hide();
                    var principalForm = new PrincipalForm(clienteService, apelido);
                    principalForm.ShowDialog();
                    this.Close();
                }
            }
            catch (ErroDoServidorException ex)
            {
                MessageBox.Show(ex.Message, ex.Codigo);
            }
            catch (TimeoutException)
            {
                MessageBox.Show("O servidor não respondeu.", "Timeout");
            }
            finally
            {
                btnEntrar.Enabled = true;
            }
        }
    }
}
