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
        panel2 = new Panel();
        dgvHistorico = new DataGridView();
        txtEnviado = new TextBox();
        panel3 = new Panel();
        textoRecebido1 = new RichTextBox();
        btnEnviar = new Button();
        lstContatos = new ListBox();
        panel1 = new Panel();
        groupBox2 = new GroupBox();
        lstOnLine = new ListBox();
        groupBox1 = new GroupBox();
        listBox2 = new ListBox();
        listBox1 = new ListBox();
        flpHistorico = new FlowLayoutPanel();
        panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistorico).BeginInit();
        panel3.SuspendLayout();
        panel1.SuspendLayout();
        groupBox2.SuspendLayout();
        groupBox1.SuspendLayout();
        SuspendLayout();
        // 
        // panel2
        // 
        panel2.BorderStyle = BorderStyle.FixedSingle;
        panel2.Controls.Add(flpHistorico);
        panel2.Controls.Add(dgvHistorico);
        panel2.Controls.Add(txtEnviado);
        panel2.Controls.Add(panel3);
        panel2.Controls.Add(btnEnviar);
        panel2.Location = new Point(284, 9);
        panel2.Margin = new Padding(4, 3, 4, 3);
        panel2.Name = "panel2";
        panel2.Size = new Size(634, 491);
        panel2.TabIndex = 12;
        // 
        // dgvHistorico
        // 
        dgvHistorico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHistorico.Location = new Point(42, 287);
        dgvHistorico.Name = "dgvHistorico";
        dgvHistorico.Size = new Size(233, 116);
        dgvHistorico.TabIndex = 8;
        // 
        // txtEnviado
        // 
        txtEnviado.Location = new Point(42, 191);
        txtEnviado.Margin = new Padding(4, 3, 4, 3);
        txtEnviado.Name = "txtEnviado";
        txtEnviado.Size = new Size(233, 23);
        txtEnviado.TabIndex = 0;
        // 
        // panel3
        // 
        panel3.BorderStyle = BorderStyle.FixedSingle;
        panel3.Controls.Add(textoRecebido1);
        panel3.Location = new Point(42, 65);
        panel3.Margin = new Padding(4, 3, 4, 3);
        panel3.Name = "panel3";
        panel3.Size = new Size(233, 115);
        panel3.TabIndex = 0;
        // 
        // textoRecebido1
        // 
        textoRecebido1.BackColor = Color.FromArgb(224, 224, 224);
        textoRecebido1.BorderStyle = BorderStyle.None;
        textoRecebido1.Location = new Point(-1, -1);
        textoRecebido1.Margin = new Padding(4, 3, 4, 3);
        textoRecebido1.Name = "textoRecebido1";
        textoRecebido1.ReadOnly = true;
        textoRecebido1.Size = new Size(233, 115);
        textoRecebido1.TabIndex = 4;
        textoRecebido1.Text = "";
        // 
        // btnEnviar
        // 
        btnEnviar.Location = new Point(187, 220);
        btnEnviar.Margin = new Padding(4, 3, 4, 3);
        btnEnviar.Name = "btnEnviar";
        btnEnviar.Size = new Size(88, 27);
        btnEnviar.TabIndex = 1;
        btnEnviar.Text = "Enviar";
        btnEnviar.UseVisualStyleBackColor = true;
        btnEnviar.Click += btnEnviar_Click;
        // 
        // lstContatos
        // 
        lstContatos.BackColor = SystemColors.Control;
        lstContatos.BorderStyle = BorderStyle.None;
        lstContatos.Font = new Font("Segoe UI", 10F);
        lstContatos.FormattingEnabled = true;
        lstContatos.ItemHeight = 17;
        lstContatos.Location = new Point(17, 20);
        lstContatos.Name = "lstContatos";
        lstContatos.Size = new Size(195, 221);
        lstContatos.Sorted = true;
        lstContatos.TabIndex = 9;
        lstContatos.SelectedIndexChanged += lstContatos_SelectedIndexChanged;
        // 
        // panel1
        // 
        panel1.BorderStyle = BorderStyle.FixedSingle;
        panel1.Controls.Add(groupBox2);
        panel1.Controls.Add(groupBox1);
        panel1.Controls.Add(listBox2);
        panel1.Controls.Add(listBox1);
        panel1.Location = new Point(13, 9);
        panel1.Margin = new Padding(4, 3, 4, 3);
        panel1.Name = "panel1";
        panel1.Size = new Size(263, 491);
        panel1.TabIndex = 11;
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(lstOnLine);
        groupBox2.Font = new Font("Segoe UI", 11F);
        groupBox2.Location = new Point(16, 316);
        groupBox2.Margin = new Padding(4, 3, 4, 3);
        groupBox2.Name = "groupBox2";
        groupBox2.Padding = new Padding(4, 3, 4, 3);
        groupBox2.Size = new Size(230, 155);
        groupBox2.TabIndex = 9;
        groupBox2.TabStop = false;
        groupBox2.Text = "On-Line";
        // 
        // lstOnLine
        // 
        lstOnLine.BackColor = SystemColors.Control;
        lstOnLine.BorderStyle = BorderStyle.None;
        lstOnLine.Font = new Font("Segoe UI", 10F);
        lstOnLine.FormattingEnabled = true;
        lstOnLine.ItemHeight = 17;
        lstOnLine.Location = new Point(17, 20);
        lstOnLine.Name = "lstOnLine";
        lstOnLine.Size = new Size(195, 119);
        lstOnLine.Sorted = true;
        lstOnLine.TabIndex = 10;
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(lstContatos);
        groupBox1.Font = new Font("Segoe UI", 11F);
        groupBox1.Location = new Point(16, 14);
        groupBox1.Margin = new Padding(4, 3, 4, 3);
        groupBox1.Name = "groupBox1";
        groupBox1.Padding = new Padding(4, 3, 4, 3);
        groupBox1.Size = new Size(230, 268);
        groupBox1.TabIndex = 8;
        groupBox1.TabStop = false;
        groupBox1.Text = "Conversas";
        // 
        // listBox2
        // 
        listBox2.BackColor = SystemColors.Control;
        listBox2.BorderStyle = BorderStyle.None;
        listBox2.FormattingEnabled = true;
        listBox2.ItemHeight = 15;
        listBox2.Location = new Point(-1, 308);
        listBox2.Margin = new Padding(4, 3, 4, 3);
        listBox2.Name = "listBox2";
        listBox2.Size = new Size(264, 180);
        listBox2.TabIndex = 1;
        // 
        // listBox1
        // 
        listBox1.BackColor = SystemColors.Control;
        listBox1.BorderStyle = BorderStyle.FixedSingle;
        listBox1.FormattingEnabled = true;
        listBox1.ItemHeight = 15;
        listBox1.Location = new Point(-1, -1);
        listBox1.Margin = new Padding(4, 3, 4, 3);
        listBox1.Name = "listBox1";
        listBox1.Size = new Size(263, 302);
        listBox1.TabIndex = 0;
        // 
        // flpHistorico
        // 
        flpHistorico.AutoScroll = true;
        flpHistorico.BackColor = Color.White;
        flpHistorico.FlowDirection = FlowDirection.TopDown;
        flpHistorico.Location = new Point(301, 65);
        flpHistorico.Name = "flpHistorico";
        flpHistorico.Size = new Size(305, 338);
        flpHistorico.TabIndex = 9;
        flpHistorico.WrapContents = false;
        // 
        // PrincipalForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(931, 508);
        Controls.Add(panel2);
        Controls.Add(panel1);
        MaximizeBox = false;
        MaximumSize = new Size(947, 547);
        MinimumSize = new Size(947, 547);
        Name = "PrincipalForm";
        Text = "MensageiroIF";
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistorico).EndInit();
        panel3.ResumeLayout(false);
        panel1.ResumeLayout(false);
        groupBox2.ResumeLayout(false);
        groupBox1.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel panel2;
    private TextBox txtEnviado;
    private RichTextBox textoRecebido2;
    private Panel panel3;
    private RichTextBox textoRecebido1;
    private Button btnEnviar;
    private Panel panel1;
    private GroupBox groupBox2;
    private GroupBox groupBox1;
    private ListBox listBox2;
    private ListBox listBox1;
    private DataGridView dgvHistorico;
    private ListBox lstContatos;
    private ListBox lstOnLine;
    private FlowLayoutPanel flpHistorico;
}
