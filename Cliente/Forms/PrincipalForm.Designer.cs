namespace Cliente;

partial class FormPrincipal
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        button2 = new Button();
        nome2 = new Label();
        textoEnviado2 = new TextBox();
        textoEnviado1 = new TextBox();
        panel4 = new Panel();
        textoRecebido2 = new RichTextBox();
        nome1 = new Label();
        panel3 = new Panel();
        textoRecebido1 = new RichTextBox();
        button1 = new Button();
        panel1 = new Panel();
        groupBox2 = new GroupBox();
        groupBox1 = new GroupBox();
        listBox2 = new ListBox();
        listBox1 = new ListBox();
        panel2.SuspendLayout();
        panel4.SuspendLayout();
        panel3.SuspendLayout();
        panel1.SuspendLayout();
        SuspendLayout();
        // 
        // panel2
        // 
        panel2.BorderStyle = BorderStyle.FixedSingle;
        panel2.Controls.Add(button2);
        panel2.Controls.Add(nome2);
        panel2.Controls.Add(textoEnviado2);
        panel2.Controls.Add(textoEnviado1);
        panel2.Controls.Add(panel4);
        panel2.Controls.Add(nome1);
        panel2.Controls.Add(panel3);
        panel2.Controls.Add(button1);
        panel2.Location = new Point(284, 9);
        panel2.Margin = new Padding(4, 3, 4, 3);
        panel2.Name = "panel2";
        panel2.Size = new Size(634, 491);
        panel2.TabIndex = 12;
        // 
        // button2
        // 
        button2.Location = new Point(470, 187);
        button2.Margin = new Padding(4, 3, 4, 3);
        button2.Name = "button2";
        button2.Size = new Size(88, 27);
        button2.TabIndex = 3;
        button2.Text = "Enviar 2";
        button2.UseVisualStyleBackColor = true;
        button2.Click += button2_Click;
        // 
        // nome2
        // 
        nome2.AutoSize = true;
        nome2.Location = new Point(321, 16);
        nome2.Margin = new Padding(4, 0, 4, 0);
        nome2.Name = "nome2";
        nome2.Size = new Size(38, 15);
        nome2.TabIndex = 7;
        nome2.Text = "label2";
        // 
        // textoEnviado2
        // 
        textoEnviado2.Location = new Point(324, 35);
        textoEnviado2.Margin = new Padding(4, 3, 4, 3);
        textoEnviado2.Name = "textoEnviado2";
        textoEnviado2.Size = new Size(116, 23);
        textoEnviado2.TabIndex = 2;
        // 
        // textoEnviado1
        // 
        textoEnviado1.Location = new Point(42, 35);
        textoEnviado1.Margin = new Padding(4, 3, 4, 3);
        textoEnviado1.Name = "textoEnviado1";
        textoEnviado1.Size = new Size(116, 23);
        textoEnviado1.TabIndex = 0;
        // 
        // panel4
        // 
        panel4.BorderStyle = BorderStyle.FixedSingle;
        panel4.Controls.Add(textoRecebido2);
        panel4.Location = new Point(324, 65);
        panel4.Margin = new Padding(4, 3, 4, 3);
        panel4.Name = "panel4";
        panel4.Size = new Size(233, 115);
        panel4.TabIndex = 1;
        // 
        // textoRecebido2
        // 
        textoRecebido2.BackColor = Color.FromArgb(224, 224, 224);
        textoRecebido2.BorderStyle = BorderStyle.None;
        textoRecebido2.Location = new Point(-1, -1);
        textoRecebido2.Margin = new Padding(4, 3, 4, 3);
        textoRecebido2.Name = "textoRecebido2";
        textoRecebido2.ReadOnly = true;
        textoRecebido2.Size = new Size(233, 115);
        textoRecebido2.TabIndex = 6;
        textoRecebido2.Text = "";
        // 
        // nome1
        // 
        nome1.AutoSize = true;
        nome1.Location = new Point(38, 16);
        nome1.Margin = new Padding(4, 0, 4, 0);
        nome1.Name = "nome1";
        nome1.Size = new Size(38, 15);
        nome1.TabIndex = 5;
        nome1.Text = "label1";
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
        // button1
        // 
        button1.Location = new Point(188, 187);
        button1.Margin = new Padding(4, 3, 4, 3);
        button1.Name = "button1";
        button1.Size = new Size(88, 27);
        button1.TabIndex = 1;
        button1.Text = "Enviar 1";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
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
        groupBox2.Location = new Point(16, 316);
        groupBox2.Margin = new Padding(4, 3, 4, 3);
        groupBox2.Name = "groupBox2";
        groupBox2.Padding = new Padding(4, 3, 4, 3);
        groupBox2.Size = new Size(230, 155);
        groupBox2.TabIndex = 9;
        groupBox2.TabStop = false;
        groupBox2.Text = "On-Line";
        // 
        // groupBox1
        // 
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
        // FormPrincipal
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(931, 508);
        Controls.Add(panel2);
        Controls.Add(panel1);
        MaximizeBox = false;
        MaximumSize = new Size(947, 547);
        MinimumSize = new Size(947, 547);
        Name = "FormPrincipal";
        Text = "MensageiroIF";
        Load += Form1_Load;
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        panel4.ResumeLayout(false);
        panel3.ResumeLayout(false);
        panel1.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel panel2;
    private Button button2;
    private Label nome2;
    private TextBox textoEnviado2;
    private TextBox textoEnviado1;
    private Panel panel4;
    private RichTextBox textoRecebido2;
    private Label nome1;
    private Panel panel3;
    private RichTextBox textoRecebido1;
    private Button button1;
    private Panel panel1;
    private GroupBox groupBox2;
    private GroupBox groupBox1;
    private ListBox listBox2;
    private ListBox listBox1;
}
