namespace WindowsFormsApp1
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.textoEnviado2 = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.textoEnviado1 = new System.Windows.Forms.TextBox();
            this.textoRecebido2 = new System.Windows.Forms.RichTextBox();
            this.textoRecebido1 = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.nome1 = new System.Windows.Forms.Label();
            this.nome2 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textoEnviado2
            // 
            this.textoEnviado2.Location = new System.Drawing.Point(80, 27);
            this.textoEnviado2.Name = "textoEnviado2";
            this.textoEnviado2.Size = new System.Drawing.Size(100, 20);
            this.textoEnviado2.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // textoEnviado1
            // 
            this.textoEnviado1.Location = new System.Drawing.Point(509, 27);
            this.textoEnviado1.Name = "textoEnviado1";
            this.textoEnviado1.Size = new System.Drawing.Size(100, 20);
            this.textoEnviado1.TabIndex = 2;
            // 
            // textoRecebido2
            // 
            this.textoRecebido2.Location = new System.Drawing.Point(80, 91);
            this.textoRecebido2.Name = "textoRecebido2";
            this.textoRecebido2.ReadOnly = true;
            this.textoRecebido2.Size = new System.Drawing.Size(171, 225);
            this.textoRecebido2.TabIndex = 4;
            this.textoRecebido2.Text = "";
            this.textoRecebido2.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // textoRecebido1
            // 
            this.textoRecebido1.Location = new System.Drawing.Point(509, 91);
            this.textoRecebido1.Name = "textoRecebido1";
            this.textoRecebido1.ReadOnly = true;
            this.textoRecebido1.Size = new System.Drawing.Size(189, 225);
            this.textoRecebido1.TabIndex = 6;
            this.textoRecebido1.Text = "";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(123, 322);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Enviar 1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(566, 322);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 3;
            this.button2.Text = "Enviar 2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // nome1
            // 
            this.nome1.AutoSize = true;
            this.nome1.Location = new System.Drawing.Point(77, 8);
            this.nome1.Name = "nome1";
            this.nome1.Size = new System.Drawing.Size(35, 13);
            this.nome1.TabIndex = 5;
            this.nome1.Text = "label1";
            // 
            // nome2
            // 
            this.nome2.AutoSize = true;
            this.nome2.Location = new System.Drawing.Point(506, 8);
            this.nome2.Name = "nome2";
            this.nome2.Size = new System.Drawing.Size(35, 13);
            this.nome2.TabIndex = 7;
            this.nome2.Text = "label2";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(13, 13);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(775, 425);
            this.tabControl1.TabIndex = 8;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.comboBox1);
            this.tabPage1.Controls.Add(this.textoRecebido2);
            this.tabPage1.Controls.Add(this.textoEnviado2);
            this.tabPage1.Controls.Add(this.nome2);
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this.button2);
            this.tabPage1.Controls.Add(this.nome1);
            this.tabPage1.Controls.Add(this.textoRecebido1);
            this.tabPage1.Controls.Add(this.textoEnviado1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(767, 399);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(767, 399);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "ddw",
            "feseg",
            "rdh",
            "r",
            "hr",
            "hre",
            "h",
            "reh",
            "r"});
            this.comboBox1.Location = new System.Drawing.Point(321, 64);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.ResumeLayout(false);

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
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}

