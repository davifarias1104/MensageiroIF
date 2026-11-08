using Nucleo.entidades;
using Cliente.servicos;
using System.ComponentModel;

namespace Cliente.forms;

public sealed record LinhaHistorico(DateTime DataHora, string Autor, string Conteudo);

public partial class FormPrincipal : Form
{
    private readonly ClienteService _cliente;
    private readonly string _apelido;
    private readonly BindingList<LinhaHistorico> _linhas = new BindingList<LinhaHistorico>();

    public FormPrincipal(ClienteService cliente, string apelido)
    {
        InitializeComponent();
        _cliente = cliente;
        _apelido = apelido;
        dgvHistorico.DataSource = _linhas;
        _cliente.MensagemRecebida += AoReceberMensagem;
    }

    // Async permite o uso do operador "await", o que impede que o programa trave enquanto espera uma resposta.
    private async void btnEnviar_Click(object sender, EventArgs e)
    {
        if (lstContatos.SelectedItem is not string destinatario)
        {
            MessageBox.Show("Selecione um contato.");
            return;
        }
        var texto = textoEnviado1.Text.Trim();
        if (texto.Length == 0)
            return;

        btnEnviar.Enabled = false;
        try
        {
            DateTime dataUtc = await _cliente.EnviarAsync(destinatario, texto);
            _linhas.Add(new LinhaHistorico(dataUtc.ToLocalTime(), _apelido, texto));
            textoEnviado1.Clear();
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
