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
        pnlAnexo = new Panel();
        btnRmvAnexo = new Button();
        lblAnexo = new Label();
        btnAnexar = new PictureBox();
        TitleBar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)Minimize).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Maximize).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Close).BeginInit();
        panel1.SuspendLayout();
        pnlAnexo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)btnAnexar).BeginInit();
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
        label1.BackColor = Color.Transparent;
        label1.Font = new Font("Trebuchet MS", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.ForeColor = Color.White;
        label1.Location = new Point(3, 3);
        label1.Name = "label1";
        label1.Size = new Size(109, 22);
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
        flpHistorico.Size = new Size(764, 462);
        flpHistorico.TabIndex = 9;
        flpHistorico.WrapContents = false;
        // 
        // lstContatos
        // 
        lstContatos.BackColor = Color.White;
        lstContatos.BorderStyle = BorderStyle.None;
        lstContatos.Font = new Font("Tahoma", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lstContatos.FormattingEnabled = true;
        lstContatos.Location = new Point(7, 22);
        lstContatos.Name = "lstContatos";
        lstContatos.Size = new Size(159, 464);
        lstContatos.Sorted = true;
        lstContatos.TabIndex = 9;
        lstContatos.SelectedIndexChanged += lstContatos_SelectedIndexChanged;
        // 
        // btnEnviar
        // 
        btnEnviar.FlatStyle = FlatStyle.System;
        btnEnviar.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
        txtEnviado.BorderStyle = BorderStyle.FixedSingle;
        txtEnviado.ImeMode = ImeMode.NoControl;
        txtEnviado.Location = new Point(176, 499);
        txtEnviado.Margin = new Padding(4, 3, 4, 3);
        txtEnviado.Name = "txtEnviado";
        txtEnviado.Size = new Size(661, 23);
        txtEnviado.TabIndex = 0;
        // 
        // panel1
        // 
        panel1.BackColor = Color.FromArgb(236, 233, 216);
        panel1.Controls.Add(txtEnviado);
        panel1.Controls.Add(pnlAnexo);
        panel1.Controls.Add(btnAnexar);
        panel1.Controls.Add(lstContatos);
        panel1.Controls.Add(flpHistorico);
        panel1.Controls.Add(btnEnviar);
        panel1.Location = new Point(2, 11);
        panel1.Name = "panel1";
        panel1.Size = new Size(943, 534);
        panel1.TabIndex = 11;
        // 
        // pnlAnexo
        // 
        pnlAnexo.BackColor = Color.FromArgb(225, 238, 250);
        pnlAnexo.Controls.Add(btnRmvAnexo);
        pnlAnexo.Controls.Add(lblAnexo);
        pnlAnexo.Location = new Point(171, 456);
        pnlAnexo.Name = "pnlAnexo";
        pnlAnexo.Size = new Size(219, 30);
        pnlAnexo.TabIndex = 10;
        pnlAnexo.Visible = false;
        // 
        // btnRmvAnexo
        // 
        btnRmvAnexo.BackColor = Color.IndianRed;
        btnRmvAnexo.FlatStyle = FlatStyle.Flat;
        btnRmvAnexo.Location = new Point(198, -5);
        btnRmvAnexo.Name = "btnRmvAnexo";
        btnRmvAnexo.Size = new Size(25, 25);
        btnRmvAnexo.TabIndex = 1;
        btnRmvAnexo.Text = "x";
        btnRmvAnexo.UseVisualStyleBackColor = false;
        btnRmvAnexo.Click += btnRmvAnexo_Click;
        // 
        // lblAnexo
        // 
        lblAnexo.AutoSize = true;
        lblAnexo.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblAnexo.Location = new Point(3, 3);
        lblAnexo.Name = "lblAnexo";
        lblAnexo.Size = new Size(44, 18);
        lblAnexo.TabIndex = 0;
        lblAnexo.Text = "label2";
        // 
        // btnAnexar
        // 
        btnAnexar.BackColor = Color.FromArgb(236, 233, 216);
        btnAnexar.Image = Properties.Resources.Anexar;
        btnAnexar.Location = new Point(146, 497);
        btnAnexar.Name = "btnAnexar";
        btnAnexar.Size = new Size(27, 27);
        btnAnexar.SizeMode = PictureBoxSizeMode.Zoom;
        btnAnexar.TabIndex = 4;
        btnAnexar.TabStop = false;
        btnAnexar.Click += btnAnexar_Click;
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
        pnlAnexo.ResumeLayout(false);
        pnlAnexo.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)btnAnexar).EndInit();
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
    private PictureBox btnAnexar;
    private Panel pnlAnexo;
    private Label lblAnexo;
    private Button btnRmvAnexo;
}
