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
        lblTitulo = new Label();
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
        pnlAba = new Panel();
        lblStatus = new Label();
        lblNome = new Label();
        panel6 = new Panel();
        label2 = new Label();
        panel5 = new Panel();
        label3 = new Label();
        panel4 = new Panel();
        lstOnline = new ListBox();
        panel3 = new Panel();
        panel2 = new Panel();
        btnAnexar = new PictureBox();
        TitleBar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)Minimize).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Maximize).BeginInit();
        ((System.ComponentModel.ISupportInitialize)Close).BeginInit();
        panel1.SuspendLayout();
        pnlAnexo.SuspendLayout();
        pnlAba.SuspendLayout();
        panel6.SuspendLayout();
        panel5.SuspendLayout();
        panel4.SuspendLayout();
        panel3.SuspendLayout();
        panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)btnAnexar).BeginInit();
        SuspendLayout();
        // 
        // TitleBar
        // 
        TitleBar.Controls.Add(lblTitulo);
        TitleBar.Controls.Add(Minimize);
        TitleBar.Controls.Add(Maximize);
        TitleBar.Controls.Add(Close);
        TitleBar.Location = new Point(0, 0);
        TitleBar.Name = "TitleBar";
        TitleBar.Size = new Size(947, 28);
        TitleBar.TabIndex = 10;
        TitleBar.MouseDown += TitleBar_MouseDown;
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.BackColor = Color.Transparent;
        lblTitulo.Font = new Font("Trebuchet MS", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTitulo.ForeColor = Color.White;
        lblTitulo.Location = new Point(3, 3);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(109, 22);
        lblTitulo.TabIndex = 3;
        lblTitulo.Text = "MensageiroIF";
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
        flpHistorico.Location = new Point(2, 10);
        flpHistorico.Name = "flpHistorico";
        flpHistorico.Size = new Size(760, 436);
        flpHistorico.TabIndex = 9;
        flpHistorico.WrapContents = false;
        // 
        // lstContatos
        // 
        lstContatos.BackColor = Color.White;
        lstContatos.BorderStyle = BorderStyle.None;
        lstContatos.Font = new Font("Tahoma", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lstContatos.FormattingEnabled = true;
        lstContatos.Location = new Point(2, 8);
        lstContatos.Name = "lstContatos";
        lstContatos.Size = new Size(155, 272);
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
        panel1.Controls.Add(pnlAnexo);
        panel1.Controls.Add(pnlAba);
        panel1.Controls.Add(panel6);
        panel1.Controls.Add(panel5);
        panel1.Controls.Add(panel4);
        panel1.Controls.Add(panel3);
        panel1.Controls.Add(panel2);
        panel1.Controls.Add(txtEnviado);
        panel1.Controls.Add(btnAnexar);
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
        pnlAnexo.Location = new Point(173, 454);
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
        // pnlAba
        // 
        pnlAba.BackColor = Color.FromArgb(0, 84, 227);
        pnlAba.Controls.Add(lblStatus);
        pnlAba.Controls.Add(lblNome);
        pnlAba.Location = new Point(171, 27);
        pnlAba.Name = "pnlAba";
        pnlAba.Size = new Size(327, 18);
        pnlAba.TabIndex = 16;
        pnlAba.Visible = false;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblStatus.ForeColor = Color.White;
        lblStatus.Location = new Point(272, 5);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(42, 14);
        lblStatus.TabIndex = 1;
        lblStatus.Text = "Status";
        // 
        // lblNome
        // 
        lblNome.AutoSize = true;
        lblNome.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblNome.ForeColor = Color.White;
        lblNome.Location = new Point(0, 0);
        lblNome.Name = "lblNome";
        lblNome.Size = new Size(51, 18);
        lblNome.TabIndex = 0;
        lblNome.Text = "Nome";
        // 
        // panel6
        // 
        panel6.BackColor = Color.FromArgb(0, 84, 227);
        panel6.Controls.Add(label2);
        panel6.Location = new Point(7, 27);
        panel6.Name = "panel6";
        panel6.Size = new Size(87, 18);
        panel6.TabIndex = 15;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label2.ForeColor = Color.White;
        label2.Location = new Point(0, 0);
        label2.Name = "label2";
        label2.Size = new Size(74, 18);
        label2.TabIndex = 0;
        label2.Text = "Contatos";
        // 
        // panel5
        // 
        panel5.BackColor = Color.FromArgb(0, 84, 227);
        panel5.Controls.Add(label3);
        panel5.Location = new Point(7, 321);
        panel5.Name = "panel5";
        panel5.Size = new Size(87, 18);
        panel5.TabIndex = 14;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label3.ForeColor = Color.White;
        label3.Location = new Point(3, 0);
        label3.Name = "label3";
        label3.Size = new Size(57, 18);
        label3.TabIndex = 11;
        label3.Text = "Online";
        // 
        // panel4
        // 
        panel4.BackColor = Color.FromArgb(0, 84, 227);
        panel4.Controls.Add(lstOnline);
        panel4.Location = new Point(7, 332);
        panel4.Name = "panel4";
        panel4.Size = new Size(159, 154);
        panel4.TabIndex = 13;
        // 
        // lstOnline
        // 
        lstOnline.BackColor = Color.White;
        lstOnline.BorderStyle = BorderStyle.None;
        lstOnline.Font = new Font("Tahoma", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lstOnline.FormattingEnabled = true;
        lstOnline.Location = new Point(2, 8);
        lstOnline.Name = "lstOnline";
        lstOnline.SelectionMode = SelectionMode.None;
        lstOnline.Size = new Size(155, 144);
        lstOnline.Sorted = true;
        lstOnline.TabIndex = 12;
        // 
        // panel3
        // 
        panel3.BackColor = Color.FromArgb(0, 84, 227);
        panel3.Controls.Add(lstContatos);
        panel3.Location = new Point(7, 38);
        panel3.Name = "panel3";
        panel3.Size = new Size(159, 282);
        panel3.TabIndex = 12;
        // 
        // panel2
        // 
        panel2.BackColor = Color.FromArgb(0, 84, 227);
        panel2.Controls.Add(flpHistorico);
        panel2.Location = new Point(171, 38);
        panel2.Name = "panel2";
        panel2.Size = new Size(764, 448);
        panel2.TabIndex = 11;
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
        pnlAba.ResumeLayout(false);
        pnlAba.PerformLayout();
        panel6.ResumeLayout(false);
        panel6.PerformLayout();
        panel5.ResumeLayout(false);
        panel5.PerformLayout();
        panel4.ResumeLayout(false);
        panel3.ResumeLayout(false);
        panel2.ResumeLayout(false);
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
    private Label lblTitulo;
    private PictureBox btnAnexar;
    private Panel pnlAnexo;
    private Label lblAnexo;
    private Button btnRmvAnexo;
    private Label label2;
    private ListBox lstOnline;
    private Label label3;
    private Panel panel2;
    private Panel panel3;
    private Panel panel4;
    private Panel panel6;
    private Panel panel5;
    private Panel pnlAba;
    private Label lblStatus;
    private Label lblNome;
}
