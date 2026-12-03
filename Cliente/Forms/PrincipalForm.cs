using Nucleo.entidades;
using Cliente.servicos;
using System.Globalization;
using Nucleo.protocolo;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;
using System.Diagnostics;

namespace Cliente.forms;

public partial class PrincipalForm : Form
{
    public const int WM_NCLBUTTONDOWN = 0xA1;
    public const int HTCAPTION = 0x2;

    private readonly ClienteService _cliente;
    private readonly string _apelido;
    private string? _arquivoSelecionado;
    private bool _saindo;
    private int spc;

    public PrincipalForm(ClienteService cliente, string apelido)
    {
        InitializeComponent();
        _cliente = cliente;
        _apelido = apelido;

        this.Text = "MensageiroIF - " + _apelido;
        lblTitulo.Text = "MensageiroIF - " + _apelido;

        spc = flpHistorico.ClientSize.Width - 35;

        this.AcceptButton = btnEnviar;

        _cliente.MensagemRecebida += AoReceberMensagem;
        _cliente.PresencaAlterada += AoAlterarPresenca;

        TitleBar.Paint += new PaintEventHandler(TitleBar_Draw);
        this.Load += PrincipalForm_Load;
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

    private async void PrincipalForm_Load(object? sender, EventArgs e)
    {
        await AtualizarContatos();
    }

    // Async permite o uso do operador "await", o que impede que o programa trave enquanto espera uma resposta.
    private async void btnEnviar_Click(object sender, EventArgs e)
    {
        if (lstContatos.SelectedItem is not string destinatario)
        {
            MessageBox.Show("Selecione um contato.");
            return;
        }

        string texto = txtEnviado.Text.Trim();

        if (texto.Length == 0 && _arquivoSelecionado is null)
            return;

        btnEnviar.Enabled = false;
        btnAnexar.Enabled = false;
        try
        {
            if (_arquivoSelecionado is not null)
            {
                FileInfo info = new FileInfo(_arquivoSelecionado);
                byte[] bytes = await File.ReadAllBytesAsync(_arquivoSelecionado);
                string base64 = Convert.ToBase64String(bytes);

                // Aqui é outro PedidoAsync, só que bem mais completo.
                IReadOnlyList<string> resp = await _cliente.PedidoAsync(r => r.Campos, "ARQUIVO", destinatario, texto, info.Name, base64);

                // resp[0] para DateTime.
                DateTime dataUtc = DateTime.Parse(resp[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToLocalTime();

                string txtExibir = string.IsNullOrEmpty(texto) ? $"[Arquivo: {info.Name}]" : $"{texto}";
                BalaoMensagem(dataUtc, _apelido, txtExibir, resp[1]);
                limparAnexo();
            }
            else
            {
                DateTime dataUtc = await _cliente.PedidoAsync(r => DateTime.Parse(r.Campos[0],
                    CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToLocalTime(),
                    "ENVIAR", destinatario, "TEXTO", texto, "");

                BalaoMensagem(dataUtc, _apelido, texto);
            }
            txtEnviado.Clear();
        }
        catch (ErroDoServidorException ex)
        {
            MessageBox.Show(ex.Message, ex.Codigo);
        }
        catch (TimeoutException ex)
        {
            MessageBox.Show(ex.Message, "Sem resposta");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro desconhecido: {ex.Message}", "Erro");
        }
        finally
        {
            btnEnviar.Enabled = true;
            btnAnexar.Enabled = true;
        }
    }

    private void btnAnexar_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new OpenFileDialog { Title = "Selecione um arquivo para enviar" };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        FileInfo info = new FileInfo(dialog.FileName);

        if (info.Length > 5 * 1024 * 1024)
        {
            MessageBox.Show("O arquivo deve ter no máximo 5 MB.");
            return;
        }

        _arquivoSelecionado = dialog.FileName;
        lblAnexo.Text = $"@ {info.Name}";
        pnlAnexo.Visible = true;
        txtEnviado.Focus();
    }

    private void AoReceberMensagem(Mensagem m)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => AoReceberMensagem(m));
            return;
        }

        // Aviso do sistema: aparece só na conversa da pessoa citada
        if (m.Tipo == Mensagem.TipoMensagem.Sistema)
        {
            if (lstContatos.SelectedItem is string alvo && m.Conteudo.StartsWith(alvo + " ", StringComparison.OrdinalIgnoreCase))
                BalaoMensagem(m.DataHora.ToLocalTime(), m.Remetente, m.Conteudo);
            return;
        }

        if (!lstContatos.Items.Cast<string>().Any(c => c.Equals(m.Remetente, StringComparison.OrdinalIgnoreCase))
            && !m.Remetente.Equals(_apelido, StringComparison.OrdinalIgnoreCase))
            lstContatos.Items.Add(m.Remetente);

        if (lstContatos.SelectedItem is string selecionado && selecionado.Equals(m.Remetente, StringComparison.OrdinalIgnoreCase))
        {
            lblStatus.Text = "ONLINE";
            BalaoMensagem(m.DataHora.ToLocalTime(), m.Remetente, m.Conteudo, m.NomeArquivo);
        }
    }

    private void AoAlterarPresenca(string apelido, bool online)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => AoAlterarPresenca(apelido, online));
            return;
        }

        if (string.IsNullOrWhiteSpace(apelido))
            return;

        var itemOnline = lstOnline.Items.Cast<string>().FirstOrDefault(c => c.Equals(apelido, StringComparison.OrdinalIgnoreCase));

        if (online && itemOnline == null)
            lstOnline.Items.Add(apelido);
        else if (!online && itemOnline != null)
            lstOnline.Items.Remove(itemOnline);

        // Usuário novo
        bool Existe = lstContatos.Items.Cast<string>().Any(c => c.Equals(apelido, StringComparison.OrdinalIgnoreCase));

        if (!Existe && !apelido.Equals(_apelido, StringComparison.OrdinalIgnoreCase))
            lstContatos.Items.Add(apelido);

        // Caso selecionado
        if (lstContatos.SelectedItem is string selecionado && selecionado.Equals(apelido, StringComparison.OrdinalIgnoreCase))
        {
            lblStatus.Text = online ? "ONLINE" : "OFFLINE";
        }
    }

    private void BalaoMensagem(DateTime dataHora, string remetente, string conteudo, string? nomeArquivo = null)
    {
        bool msgPropria = remetente.Equals(_apelido, StringComparison.OrdinalIgnoreCase);

        Panel linhaContainer = new Panel
        {
            Width = flpHistorico.ClientSize.Width - 25,
            AutoSize = true,
            Padding = new Padding(5)
        };

        Panel balao = new Panel
        {
            BackColor = msgPropria ? Color.FromArgb(0, 120, 215) : Color.FromArgb(230, 235, 240),
            AutoSize = true,
            Padding = new Padding(10),
            MaximumSize = new Size((int)(linhaContainer.Width * 0.70), 0)
        };

        bool arquivo = !string.IsNullOrEmpty(nomeArquivo);

        Label flpTexto = new Label
        {
            Text = conteudo,
            ForeColor = arquivo ? Color.Blue : msgPropria ? Color.White : Color.Black,
            Font = new Font("Tahoma", 9.5f),
            Cursor = arquivo ? Cursors.Hand : Cursors.Default,
            AutoSize = true,
            MaximumSize = new Size(balao.MaximumSize.Width - 20, 0)
        };

        if (arquivo)
            flpTexto.Click += async (_, _) => await BaixarArquivoAsync(nomeArquivo!);

        Label flpHora = new Label
        {
            Text = $"{remetente} || {dataHora:HH:mm}",
            ForeColor = Color.Gray,
            Font = new Font("Tahoma", 7.5f),
            AutoSize = true
        };

        balao.Controls.Add(flpTexto);
        linhaContainer.Controls.Add(balao);
        linhaContainer.Controls.Add(flpHora);

        flpHistorico.Controls.Add(linhaContainer);
        linhaContainer.PerformLayout();

        if (msgPropria)
        {
            balao.Left = spc - balao.Width;
            flpHora.Left = spc - flpHora.Width;
        }
        else
        {
            balao.Left = 10;
            flpHora.Left = 10;
        }
        flpHora.Top = balao.Bottom + 2;

        flpHistorico.ScrollControlIntoView(linhaContainer);
    }

    private async Task AtualizarContatos()
    {
        // Esse Pedido Async é complicado de explicar, mas vou tentar.
        try
        {
            // "CONTATOS" é um tipo de Comando que vai ser mandado lá pro servidor
            // executar, sendo a resposta do PedidoAsync convertida de Comando para "T"
            // ("Func<Comando, T> conversor" e "return conversor(resposta);"),
            // sendo o tipo "T" o tipo de r.Campos.
            IReadOnlyList<string> contatos = await _cliente.PedidoAsync(r => r.Campos, "CONTATOS");

            var naLista = lstContatos.Items.Cast<string>();
            string[] outrosContatos = contatos
                .Where(c => !string.IsNullOrWhiteSpace(c) && !c.Equals(_apelido, StringComparison.OrdinalIgnoreCase))
                .Except(naLista, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (outrosContatos.Length > 0)
                lstContatos.Items.AddRange(outrosContatos);

            // Consulta o status atual de todos os contatos para preencher a lista de online
            foreach (string contato in lstContatos.Items.Cast<string>().ToList())
            {
                string status = await _cliente.PedidoAsync(r => r.Campos[0], "STATUS", contato);
                bool estaOnline = status.Equals("ONLINE", StringComparison.OrdinalIgnoreCase);
                AoAlterarPresenca(contato, estaOnline);
            }
        }
        catch (ErroDoServidorException ex)
        {
            MessageBox.Show(ex.Message, ex.Codigo);
        }
        catch (TimeoutException ex)
        {
            MessageBox.Show(ex.Message, "Sem resposta");
        }
    }

    private async void lstContatos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstContatos.SelectedItem is not string contatoSelecionado)
            return;

        try
        {
            string status = await _cliente.PedidoAsync(r => r.Campos[0], "STATUS", contatoSelecionado);
            lblStatus.Text = status;

            IReadOnlyList<string> resp = await _cliente.PedidoAsync(r => r.Campos, "HISTORICO", contatoSelecionado);

            if ((lstContatos.SelectedItem as string) != contatoSelecionado)
                return;

            flpHistorico.Controls.Clear();

            pnlAba.Visible = true;
            lblNome.Text = contatoSelecionado.ToString();

            foreach (string linhamsg in resp)
            {
                Comando cmdMsg = ProtocoloParser.Interpretar(linhamsg);
                Mensagem msg = ProtocoloParser.InterpretarMensagem(cmdMsg.Campos);

                BalaoMensagem(msg.DataHora.ToLocalTime(), msg.Remetente, msg.Conteudo, msg.NomeArquivo);
            }
        }
        catch (ErroDoServidorException ex)
        {
            MessageBox.Show(ex.Message, ex.Codigo);
        }
        catch (TimeoutException ex)
        {
            MessageBox.Show(ex.Message, "Sem resposta");
        }
    }

    private async Task BaixarArquivoAsync(string nomeU)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            IReadOnlyList<string> resp = await _cliente.PedidoAsync(r => r.Campos, "BAIXAR", nomeU);
            byte[] bytes = Convert.FromBase64String(resp[1]);

            Cursor = Cursors.Default;

            string extensao = Path.GetExtension(resp[0]);
            using SaveFileDialog saveDialog = new SaveFileDialog
            {
                Title = "Salvar arquivo",
                FileName = resp[0],
                Filter = string.IsNullOrEmpty(extensao)
                    ? "Todos os arquivos (*.*)|*.*"
                    : $"Arquivo (*{extensao})|*{extensao}|Todos os arquivos (*.*)|*.*"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
                return;

            string caminhoEscolhido = saveDialog.FileName;
            await File.WriteAllBytesAsync(caminhoEscolhido, bytes);

            var abrir = MessageBox.Show(
                "Arquivo salvo. Deseja abri-lo?",
                "Download concluído",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (abrir == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = caminhoEscolhido,
                    UseShellExecute = true,
                });
            }
        }
        catch (ErroDoServidorException ex)
        {
            MessageBox.Show(ex.Message, ex.Codigo);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Não foi possível abrir o arquivo: {ex.Message}", "Erro");
        }
        finally { Cursor = Cursors.Default; }
    }

    private async Task EncerrarSessaoAsync()
    {
        if (_saindo)
            return;

        _saindo = true;

        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            await _cliente.PedidoAsync(r => r, "SAIR").WaitAsync(cts.Token);
        }
        catch { }
    }

    protected override async void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_saindo)
        {
            e.Cancel = true;
            await EncerrarSessaoAsync();
            this.Close();
            return;
        }
        _cliente.MensagemRecebida -= AoReceberMensagem;
        _cliente.PresencaAlterada -= AoAlterarPresenca;
        base.OnFormClosing(e);
    }

    private void btnRmvAnexo_Click(object sender, EventArgs e)
    {
        limparAnexo();
    }

    private void limparAnexo()
    {
        _arquivoSelecionado = null;
        lblAnexo.Text = string.Empty;
        pnlAnexo.Visible = false;
    }

    private async void Close_Click(object sender, EventArgs e)
    {
        await EncerrarSessaoAsync();
        this.Close();
    }

    private void Minimize_Click(object sender, EventArgs e)
    {
        this.WindowState = FormWindowState.Minimized;
    }
}
