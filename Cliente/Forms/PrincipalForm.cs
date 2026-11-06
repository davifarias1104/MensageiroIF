using Nucleo.entidades;
using Infraestrutura.persistencia;
using Nucleo.interfaces;

namespace Cliente;

public partial class FormPrincipal : Form
{
    Conversa sessaoStr1;
    Conversa sessaoStr2;

    Usuario usuario1;
    Usuario usuario2;

    // teste -> mudar para comunicao protocolo
    Mensagem mensagem;

    RepositorioEmArquivo repositorio;

    public FormPrincipal()
    {
        usuario1 = new Usuario("Um_nome");
        usuario2 = new Usuario("Outro_nome");

        sessaoStr1 = new Conversa(usuario1, usuario2);
        sessaoStr2 = new Conversa(usuario2, usuario1);

        repositorio = new RepositorioEmArquivo();

        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        nome1.Text = usuario1.Apelido;
        nome2.Text = usuario2.Apelido;
    }

    private void button1_Click(object sender, EventArgs e)
    {
        
        if (textoEnviado1.Text.TrimEnd() != "")
        {
            mensagem = new MensagemTexto(usuario1.Apelido, usuario2.Apelido, DateTime.Now, textoEnviado1.Text);

            repositorio.Salvar(mensagem);
            textoRecebido1.Text += sessaoStr1.Enviar(textoEnviado1.Text, sessaoStr1.Usuario2, sessaoStr1.Usuario1);
        }
        textoEnviado1.Text = "";
    }

    private void button2_Click(object sender, EventArgs e)
    {
        if (textoEnviado2.Text.TrimEnd() != "")
        {
            textoRecebido1.Text += sessaoStr2.Enviar(textoEnviado2.Text, sessaoStr1.Usuario1, sessaoStr1.Usuario2);
        }
        textoEnviado2.Text = "";
    }
}
