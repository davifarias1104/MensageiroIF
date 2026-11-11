using System;
using System.Drawing.Drawing2D;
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

            this.ResizeRedraw = true;
            this.Paint += new PaintEventHandler(LoginForm_Draw);
        }

        private void LoginForm_Draw(object sender, PaintEventArgs e)
        {
            // Form minimizado
            if (this.ClientRectangle.Width == 0 || this.ClientRectangle.Height == 0)
                return;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(0, 88, 238),
                Color.FromArgb(53, 147, 255),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private async void btnEntrar_Click(object sender, EventArgs e)
        {
            string apelido = txtApelido.Text.Trim();

            if (!Usuario.EhValido(apelido)) // Validação de apelido
            {
                MessageBox.Show("Apelido deve ter 3 a 20 letras, números ou _.");
                return;
            }

            btnEntrar.Enabled = false;
            try
            {
                
                DirectoryInfo currentDir = new DirectoryInfo(AppContext.BaseDirectory);

                // Sobe a árvore de pastas até achar a pasta raiz do projeto
                while (currentDir != null && currentDir.GetFiles("MensageiroIF.sln").Length == 0)
                {
                    currentDir = currentDir.Parent;
                }

                // Instancia o canal apontando para a pasta compartilhada do servidor
                string pastaRaiz = Path.Combine(currentDir.ToString(), "Servidor\\mensageiro\\canal");
                var canal = new CanalClienteArquivo(pastaRaiz);
                var clienteService = new ClienteService(canal);

                /*
                this.Hide();
                var principalForm = new PrincipalForm(clienteService, apelido);
                principalForm.ShowDialog();
                this.Close();
                */

                canal.Iniciar(); // Inicia o Timer para escutar as respostas do servidor

                // Envia o apelido ao servidor
                var resposta = await clienteService.EntrarAsync(apelido);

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
