using Nucleo.entidades;
using Nucleo.Entidades;

namespace Cliente;

public partial class FormPrincipal : Form
{
    Conexao<string> sessaoStr1;
    Conexao<string> sessaoStr2;
    Conexao<int> sessaoInt1;
    Conexao<int> sessaoInt2;

    /*
    Contato contato1;
    Contato contato2;
    */

    Usuario usuario1;
    Usuario usuario2;

    public FormPrincipal()
    {
        usuario1 = 

        /*
        contato1 = new Contato("Um nome", "192.168.0.1");
        contato2 = new Contato("Outro nome", "192.168.0.2");
        
        sessaoStr1 = new Conexao<string>(contato1, contato2);
        sessaoStr2 = new Conexao<string>(contato2, contato1);
        sessaoInt1 = new Conexao<int>(contato1, contato2);
        sessaoInt2 = new Conexao<int>(contato2, contato1);
        */

        sessaoStr1 = new Conversa<string>(contato1, contato2);
        sessaoStr2 = new Conversa<string>(contato2, contato1);
        sessaoInt1 = new Conversa<int>(contato1, contato2);
        sessaoInt2 = new Conversa<int>(contato2, contato1);

        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        nome1.Text = contato1.Nome;
        nome2.Text = contato2.Nome;

        // Arrumar Tela de Recebimento
        contato1.MinhaTelaRecebimentos = textoRecebido1;
        contato2.MinhaTelaRecebimentos = textoRecebido1;
    }

    private void button1_Click(object sender, EventArgs e)
    {
        int intValor = 0;
        if (textoEnviado1.Text.TrimEnd() != "")
        {
            if (!int.TryParse(textoEnviado1.Text, out intValor))
            {
                sessaoStr1.Enviar(textoEnviado1.Text, sessaoStr1.destinatario,
                sessaoStr1.remetente);
            }
            else
            {
                int mensagemCriptografada = intValor * Conexao<int>.chaveCriptografia;
                sessaoInt1.Enviar(mensagemCriptografada, sessaoInt1.destinatario,
                sessaoInt1.remetente);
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
                sessaoStr2.Enviar(textoEnviado2.Text, sessaoStr2.destinatario,
                sessaoStr2.remetente);
            }
            else
            {
                int mensagemCriptografada = intValor * Conexao<int>.chaveCriptografia;
                sessaoInt2.Enviar(mensagemCriptografada, sessaoInt2.destinatario,
                sessaoInt2.remetente);
            }
        }
        textoEnviado2.Text = "";
    }
}
