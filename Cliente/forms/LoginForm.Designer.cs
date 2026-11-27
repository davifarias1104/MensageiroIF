namespace Cliente.forms
{
    partial class LoginForm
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

        private void InitializeComponent()
        {
            btnEntrar = new Button();
            txtApelido = new TextBox();
            TitleBar = new Panel();
            label1 = new Label();
            Minimize = new PictureBox();
            Maximize = new PictureBox();
            Close = new PictureBox();
            panel1 = new Panel();
            label3 = new Label();
            label2 = new Label();
            TitleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Minimize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Maximize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Close).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnEntrar
            // 
            btnEntrar.FlatStyle = FlatStyle.System;
            btnEntrar.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEntrar.Location = new Point(4, 69);
            btnEntrar.Margin = new Padding(4, 3, 4, 3);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(271, 27);
            btnEntrar.TabIndex = 1;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // txtApelido
            // 
            txtApelido.BorderStyle = BorderStyle.FixedSingle;
            txtApelido.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtApelido.Location = new Point(58, 41);
            txtApelido.Margin = new Padding(4, 3, 4, 3);
            txtApelido.Name = "txtApelido";
            txtApelido.Size = new Size(216, 22);
            txtApelido.TabIndex = 0;
            // 
            // TitleBar
            // 
            TitleBar.Controls.Add(label1);
            TitleBar.Controls.Add(Minimize);
            TitleBar.Controls.Add(Maximize);
            TitleBar.Controls.Add(Close);
            TitleBar.Location = new Point(0, 0);
            TitleBar.Name = "TitleBar";
            TitleBar.Size = new Size(282, 28);
            TitleBar.TabIndex = 3;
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
            label1.Size = new Size(65, 22);
            label1.TabIndex = 5;
            label1.Text = "LoginIF";
            // 
            // Minimize
            // 
            Minimize.Image = Properties.Resources.Minimize;
            Minimize.Location = new Point(198, 3);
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
            Maximize.Location = new Point(226, 3);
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
            Close.Location = new Point(254, 3);
            Close.Name = "Close";
            Close.Size = new Size(22, 22);
            Close.SizeMode = PictureBoxSizeMode.StretchImage;
            Close.TabIndex = 0;
            Close.TabStop = false;
            Close.Click += Close_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(236, 233, 216);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtApelido);
            panel1.Controls.Add(btnEntrar);
            panel1.Location = new Point(2, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(279, 113);
            panel1.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11F);
            label3.Location = new Point(4, 41);
            label3.Name = "label3";
            label3.Size = new Size(47, 18);
            label3.TabIndex = 3;
            label3.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(4, 5);
            label2.Name = "label2";
            label2.Size = new Size(135, 18);
            label2.TabIndex = 2;
            label2.Text = "Acesse sua conta";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 84, 227);
            ClientSize = new Size(282, 142);
            Controls.Add(TitleBar);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            MaximumSize = new Size(947, 547);
            Name = "LoginForm";
            Padding = new Padding(1, 0, 1, 1);
            Text = "Login";
            TitleBar.ResumeLayout(false);
            TitleBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Minimize).EndInit();
            ((System.ComponentModel.ISupportInitialize)Maximize).EndInit();
            ((System.ComponentModel.ISupportInitialize)Close).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnEntrar;
        private TextBox txtApelido;
        private Panel TitleBar;
        private PictureBox Minimize;
        private PictureBox Maximize;
        private PictureBox Close;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}