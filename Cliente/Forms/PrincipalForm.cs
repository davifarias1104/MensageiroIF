using Nucleo.entidades;
using Nucleo.Entidades;
using System.Net.Http.Headers;

namespace Cliente;

public partial class FormPrincipal : Form
{
    Conversa<string> sessaoStr1;
    Conversa<string> sessaoStr2;
    Conversa<int> sessaoInt1;
    Conversa<int> sessaoInt2;

    /*
    usuario usuario1;
    usuario usuario2;
    */

    Usuario usuario1;
    Usuario usuario2;

    public FormPrincipal()
    {
        usuario1 = new Usuario("Um_nome");
        usuario2 = new Usuario("Outro_nome");

        /*
        usuario1 = new usuario("Um nome", "192.168.0.1");
        usuario2 = new usuario("Outro nome", "192.168.0.2");
        
        sessaoStr1 = new Conexao<string>(usuario1, usuario2);
        sessaoStr2 = new Conexao<string>(usuario2, usuario1);
        sessaoInt1 = new Conexao<int>(usuario1, usuario2);
        sessaoInt2 = new Conexao<int>(usuario2, usuario1);
        */

        sessaoStr1 = new Conversa<string>(usuario1, usuario2);
        sessaoStr2 = new Conversa<string>(usuario2, usuario1);
        sessaoInt1 = new Conversa<int>(usuario1, usuario2);
        sessaoInt2 = new Conversa<int>(usuario2, usuario1);

        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        nome1.Text = usuario1.Apelido;
        nome2.Text = usuario2.Apelido;

        // Arrumar Tela de Recebimento
        //usuario1.MinhaTelaRecebimentos = textoRecebido1;
        //usuario2.MinhaTelaRecebimentos = textoRecebido1;
    }

    private void button1_Click(object sender, EventArgs e)
    {
        int intValor = 0;
        if (textoEnviado1.Text.TrimEnd() != "")
        {
            if (!int.TryParse(textoEnviado1.Text, out intValor))
            {
                textoRecebido1.Text += sessaoStr1.Enviar(textoEnviado1.Text, sessaoStr1.destinatario, sessaoStr1.remetente);
            }
            else
            {
                int mensagemCriptografada = intValor * Conexao<int>.chaveCriptografia;
                textoRecebido1.Text += sessaoInt1.Enviar(mensagemCriptografada, sessaoInt1.destinatario, sessaoInt1.remetente);
            }
        }
        textoEnviado1.Text = "";
    }

    private void button2_Click(object sender, EventArgs e)
    {
        int intValor = 0;
        if (textoEnviado2.Text.TrimEnd() != "")
        {
            if (!int.TryParse(textoEnviado2.Text, out intValor))
            {
                textoRecebido1.Text += sessaoStr2.Enviar(textoEnviado2.Text, sessaoStr2.destinatario, sessaoStr2.remetente);
            }
            else
            {
                int mensagemCriptografada = intValor * Conexao<int>.chaveCriptografia;
                textoRecebido1.Text += sessaoInt2.Enviar(mensagemCriptografada, sessaoInt2.destinatario, sessaoInt2.remetente);
            }
        }
        textoEnviado2.Text = "";
    }
}
