namespace Cliente
{
    partial class PrincipalForm
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            textoEnviado2 = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            textoEnviado1 = new TextBox();
            textoRecebido2 = new RichTextBox();
            textoRecebido1 = new RichTextBox();
            button1 = new Button();
            button2 = new Button();
            nome1 = new Label();
            nome2 = new Label();
            panel1 = new Panel();
            groupBox2 = new GroupBox();
            groupBox1 = new GroupBox();
            listBox2 = new ListBox();
            listBox1 = new ListBox();
            panel2 = new Panel();
            panel4 = new Panel();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // textoEnviado2
            // 
            textoEnviado2.Location = new Point(42, 328);
            textoEnviado2.Margin = new Padding(4, 3, 4, 3);
            textoEnviado2.Name = "textoEnviado2";
            textoEnviado2.Size = new Size(317, 23);
            textoEnviado2.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // textoEnviado1
            // 
            textoEnviado1.Location = new Point(42, 405);
            textoEnviado1.Margin = new Padding(4, 3, 4, 3);
            textoEnviado1.Name = "textoEnviado1";
            textoEnviado1.Size = new Size(116, 23);
            textoEnviado1.TabIndex = 2;
            // 
            // textoRecebido2
            // 
            textoRecebido2.BackColor = Color.FromArgb(224, 224, 224);
            textoRecebido2.BorderStyle = BorderStyle.None;
            textoRecebido2.Location = new Point(179, 230);
            textoRecebido2.Margin = new Padding(4, 3, 4, 3);
            textoRecebido2.Name = "textoRecebido2";
            textoRecebido2.ReadOnly = true;
            textoRecebido2.Size = new Size(43, 32);
            textoRecebido2.TabIndex = 4;
            textoRecebido2.Text = "";
            textoRecebido2.Visible = false;
            textoRecebido2.TextChanged += richTextBox1_TextChanged;
            // 
            // textoRecebido1
            // 
            textoRecebido1.BackColor = Color.FromArgb(224, 224, 224);
            textoRecebido1.BorderStyle = BorderStyle.None;
            textoRecebido1.Location = new Point(-1, -1);
            textoRecebido1.Margin = new Padding(4, 3, 4, 3);
            textoRecebido1.Name = "textoRecebido1";
            textoRecebido1.ReadOnly = true;
            textoRecebido1.Size = new Size(550, 275);
            textoRecebido1.TabIndex = 6;
            textoRecebido1.Text = "";
            // 
            // button1
            // 
            button1.Location = new Point(535, 327);
            button1.Margin = new Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new Size(57, 23);
            button1.TabIndex = 1;
            button1.Text = "Enviar 1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(166, 405);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new Size(57, 25);
            button2.TabIndex = 3;
            button2.Text = "Enviar 2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // nome1
            // 
            nome1.AutoSize = true;
            nome1.Location = new Point(42, 310);
            nome1.Margin = new Padding(4, 0, 4, 0);
            nome1.Name = "nome1";
            nome1.Size = new Size(38, 15);
            nome1.TabIndex = 5;
            nome1.Text = "label1";
            // 
            // nome2
            // 
            nome2.AutoSize = true;
            nome2.Location = new Point(39, 386);
            nome2.Margin = new Padding(4, 0, 4, 0);
            nome2.Name = "nome2";
            nome2.Size = new Size(38, 15);
            nome2.TabIndex = 7;
            nome2.Text = "label2";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(listBox2);
            panel1.Controls.Add(listBox1);
            panel1.Location = new Point(14, 14);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(263, 491);
            panel1.TabIndex = 9;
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
            groupBox1.Controls.Add(textoRecebido2);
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
            listBox1.Location = new Point(-1, -1);
            listBox1.Margin = new Padding(4, 3, 4, 3);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(263, 302);
            listBox1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(button2);
            panel2.Controls.Add(textoEnviado2);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(nome2);
            panel2.Controls.Add(nome1);
            panel2.Controls.Add(textoEnviado1);
            panel2.Controls.Add(button1);
            panel2.Location = new Point(285, 14);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(634, 491);
            panel2.TabIndex = 10;
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(textoRecebido1);
            panel4.Location = new Point(42, 32);
            panel4.Margin = new Padding(4, 3, 4, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(550, 275);
            panel4.TabIndex = 1;
            // 
            // PrincipalForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 519);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MaximumSize = new Size(949, 558);
            MinimumSize = new Size(949, 558);
            Name = "PrincipalForm";
            Text = "Form1";
            Load += Form1_Load_1;
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox textoEnviado2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox textoEnviado1;
        private System.Windows.Forms.RichTextBox textoRecebido2;
        private System.Windows.Forms.RichTextBox textoRecebido1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label nome1;
        private System.Windows.Forms.Label nome2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}

