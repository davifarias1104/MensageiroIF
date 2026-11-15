using Nucleo.entidades;
using Cliente.servicos;
using System.ComponentModel;
using System.Globalization;

namespace Cliente.forms;

public sealed record LinhaHistorico(DateTime DataHora, string Autor, string Conteudo);

public partial class PrincipalForm : Form
{
    private readonly ClienteService _cliente;
    private readonly string _apelido;
    private readonly BindingList<LinhaHistorico> _linhas = new BindingList<LinhaHistorico>();

    public PrincipalForm(ClienteService cliente, string apelido)
    {
        InitializeComponent();
        _cliente = cliente;
        _apelido = apelido;
        dgvHistorico.DataSource = _linhas;
        _cliente.MensagemRecebida += AoReceberMensagem;

        this.Load += PrincipalForm_Load;
    }

    private async void PrincipalForm_Load(object? sender, EventArgs e)
    {
        try
        {
            var contatos = await _cliente.PedidoAsync(r => r.Campos, "CONTATOS");

            lstContatos.Items.Clear();

            var outrosContatos = contatos.Where(c => !c.Equals(_apelido, StringComparison.OrdinalIgnoreCase)).ToArray();

            lstContatos.Items.AddRange(outrosContatos);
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

    // Async permite o uso do operador "await", o que impede que o programa trave enquanto espera uma resposta.
    private async void btnEnviar_Click(object sender, EventArgs e)
    {
        // Teste, mudar ao adicionar envio de arquivos
        string nomeArquivo = null;
        string tipo = nomeArquivo == null ? "TEXTO" : "ARQUIVO";
        

        if (lstContatos.SelectedItem is not string destinatario)
        {
            MessageBox.Show("Selecione um contato.");
            return;
        }
        var texto = txtEnviado.Text.Trim();
        if (texto.Length == 0)
            return;

        btnEnviar.Enabled = false;
        try
        {
            DateTime dataUtc = await _cliente.PedidoAsync(r => DateTime.Parse(r.Campos[0],
                CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                "ENVIAR", destinatario, tipo, texto, nomeArquivo ?? "");

            _linhas.Add(new LinhaHistorico(dataUtc.ToLocalTime(), _apelido, texto));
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
        finally
        {
            btnEnviar.Enabled = true;
        }
    }

    private void AoReceberMensagem(Mensagem m)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() => AoReceberMensagem(m));
            return;
        }

        _linhas.Add(new LinhaHistorico(m.DataHora.ToLocalTime(), m.Remetente, m.Conteudo));
    }
}
