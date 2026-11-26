namespace Cliente.forms;

partial class PrincipalForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        TitleBar = new Panel();
        label1 = new Label();
        Minimize = new PictureBox();
        Maximize = new PictureBox();
        Close = new PictureBox();
        flpHistorico = new FlowLayoutPanel();
        lstContatos = new ListBox();
        btnEnviar = new Button();
        txtEnviado = new TextBox();
        panel1 = new Panel();
        btnArquivo = new PictureBox();
        TitleBar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)Minimize).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Maximize).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Close).BeginInit();
        panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)btnArquivo).BeginInit();
        SuspendLayout();
        // 
        // TitleBar
        // 
        TitleBar.Controls.Add(label1);
        TitleBar.Controls.Add(Minimize);
        TitleBar.Controls.Add(Maximize);
        TitleBar.Controls.Add(Close);
        TitleBar.Location = new Point(0, 0);
        TitleBar.Name = "TitleBar";
        TitleBar.Size = new Size(947, 28);
        TitleBar.TabIndex = 10;
        TitleBar.MouseDown += TitleBar_MouseDown;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.ForeColor = Color.White;
        label1.Location = new Point(3, 3);
        label1.Name = "label1";
        label1.Size = new Size(113, 21);
        label1.TabIndex = 3;
        label1.Text = "MensageiroIF";
        // 
        // Minimize
        // 
        Minimize.Image = Properties.Resources.Minimize;
        Minimize.Location = new Point(863, 3);
        Minimize.Name = "Minimize";
        Minimize.Size = new Size(22, 22);
        Minimize.SizeMode = PictureBoxSizeMode.StretchImage;
        Minimize.TabIndex = 2;
        Minimize.TabStop = false;
        Minimize.Click += Minimize_Click;
        // 
        // Maximize
        // 
        Maximize.Image = Properties.Resources.Maximize;
        Maximize.Location = new Point(891, 3);
        Maximize.Name = "Maximize";
        Maximize.Size = new Size(22, 22);
        Maximize.SizeMode = PictureBoxSizeMode.StretchImage;
        Maximize.TabIndex = 1;
        Maximize.TabStop = false;
        // 
        // Close
        // 
        Close.BackColor = Color.Black;
        Close.BackgroundImageLayout = ImageLayout.Center;
        Close.Image = Properties.Resources.Exit;
        Close.Location = new Point(919, 3);
        Close.Name = "Close";
        Close.Size = new Size(22, 22);
        Close.SizeMode = PictureBoxSizeMode.StretchImage;
        Close.TabIndex = 0;
        Close.TabStop = false;
        Close.Click += Close_Click;
        // 
        // flpHistorico
        // 
        flpHistorico.AutoScroll = true;
        flpHistorico.BackColor = Color.White;
        flpHistorico.FlowDirection = FlowDirection.TopDown;
        flpHistorico.Location = new Point(171, 24);
        flpHistorico.Name = "flpHistorico";
        flpHistorico.Size = new Size(764, 459);
        flpHistorico.TabIndex = 9;
        flpHistorico.WrapContents = false;
        // 
        // lstContatos
        // 
        lstContatos.BackColor = Color.White;
        lstContatos.BorderStyle = BorderStyle.None;
        lstContatos.Font = new Font("Segoe UI", 10F);
        lstContatos.FormattingEnabled = true;
        lstContatos.ItemHeight = 17;
        lstContatos.Location = new Point(7, 22);
        lstContatos.Name = "lstContatos";
        lstContatos.Size = new Size(159, 459);
        lstContatos.Sorted = true;
        lstContatos.TabIndex = 9;
        lstContatos.SelectedIndexChanged += lstContatos_SelectedIndexChanged;
        // 
        // btnEnviar
        // 
        btnEnviar.Location = new Point(845, 496);
        btnEnviar.Margin = new Padding(4, 3, 4, 3);
        btnEnviar.Name = "btnEnviar";
        btnEnviar.Size = new Size(88, 27);
        btnEnviar.TabIndex = 1;
        btnEnviar.Text = "Enviar";
        btnEnviar.UseVisualStyleBackColor = true;
        btnEnviar.Click += btnEnviar_Click;
        // 
        // txtEnviado
        // 
        txtEnviado.ImeMode = ImeMode.NoControl;
        txtEnviado.Location = new Point(176, 499);
        txtEnviado.Margin = new Padding(4, 3, 4, 3);
        txtEnviado.Name = "txtEnviado";
        txtEnviado.Size = new Size(661, 23);
        txtEnviado.TabIndex = 0;
        // 
        // panel1
        // 
        panel1.BackColor = SystemColors.Control;
        panel1.Controls.Add(btnArquivo);
        panel1.Controls.Add(lstContatos);
        panel1.Controls.Add(txtEnviado);
        panel1.Controls.Add(flpHistorico);
        panel1.Controls.Add(btnEnviar);
        panel1.Location = new Point(2, 11);
        panel1.Name = "panel1";
        panel1.Size = new Size(943, 534);
        panel1.TabIndex = 11;
        // 
        // btnArquivo
        // 
        btnArquivo.BackColor = SystemColors.Control;
        btnArquivo.Image = Properties.Resources.Anexar;
        btnArquivo.Location = new Point(146, 497);
        btnArquivo.Name = "btnArquivo";
        btnArquivo.Size = new Size(27, 27);
        btnArquivo.SizeMode = PictureBoxSizeMode.Zoom;
        btnArquivo.TabIndex = 4;
        btnArquivo.TabStop = false;
        btnArquivo.Click += btnArquivo_Click;
        // 
        // PrincipalForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(0, 84, 227);
        ClientSize = new Size(947, 547);
        Controls.Add(TitleBar);
        Controls.Add(panel1);
        FormBorderStyle = FormBorderStyle.None;
        MaximizeBox = false;
        MaximumSize = new Size(947, 547);
        MinimumSize = new Size(947, 547);
        Name = "PrincipalForm";
        Text = "MensageiroIF";
        TitleBar.ResumeLayout(false);
        TitleBar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)Minimize).EndInit();
        ((System.ComponentModel.ISupportInitialize)Maximize).EndInit();
        ((System.ComponentModel.ISupportInitialize)Close).EndInit();
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)btnArquivo).EndInit();
        ResumeLayout(false);
    }

    #endregion
    private RichTextBox textoRecebido2;
    private Panel TitleBar;
    private PictureBox Minimize;
    private PictureBox Maximize;
    private PictureBox Close;
    private FlowLayoutPanel flpHistorico;
    private TextBox txtEnviado;
    private Button btnEnviar;
    private ListBox lstContatos;
    private Panel panel1;
    private Label label1;
    private PictureBox btnArquivo;
}
