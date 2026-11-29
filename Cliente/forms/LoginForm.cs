using System;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Cliente.servicos;
using Infraestrutura.comunicacao;
using Infraestrutura.comunicacao.tcp;
using Nucleo.entidades;
using Nucleo.interfaces;

namespace Cliente.forms
{
    public partial class LoginForm : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        public LoginForm()
        {
            InitializeComponent();

            this.AcceptButton = btnEntrar;
            TitleBar.Paint += new PaintEventHandler(TitleBar_Draw);
        }

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void TitleBar_Draw(object sender, PaintEventArgs e)
        {
            // Form minimizado
            if (TitleBar.ClientRectangle.Width == 0 || TitleBar.ClientRectangle.Height == 0)
                return;

            using LinearGradientBrush brush = new LinearGradientBrush(
                TitleBar.ClientRectangle,
                Color.FromArgb(0, 88, 238),
                Color.FromArgb(53, 147, 255),
                LinearGradientMode.Vertical);

            e.Graphics.FillRectangle(brush, TitleBar.ClientRectangle);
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
                //var canal = new CanalClienteArquivo(pastaRaiz);
                ICanalCliente canal = new CanalClienteTcp("127.0.0.1", 5000); // Canal TCP

                var _cliente = new ClienteService(canal);

                canal.Iniciar(); // Inicia o Timer para escutar as respostas do servidor

                // Envia o apelido ao servidor e espera uma resposta
                var resposta = await _cliente.PedidoAsync(r => r.Tipo, "LOGIN", apelido);

                if (resposta == "OK")
                {
                    // Esconde o Login e abre o formulário Principal
                    this.Hide();
                    var principalForm = new PrincipalForm(_cliente, apelido);
                    principalForm.ShowDialog();
                    this.Close();
                    return;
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
            catch (Exception ex)
            {
                MessageBox.Show($"Erro inesperado: {ex.Message}", "Erro");
            }
            finally
            {
                btnEntrar.Enabled = true;
            }
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
