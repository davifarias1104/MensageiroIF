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
            label1 = new Label();
            TitleBar = new Panel();
            Minimize = new PictureBox();
            Maximize = new PictureBox();
            Close = new PictureBox();
            TitleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Minimize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Maximize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Close).BeginInit();
            SuspendLayout();
            // 
            // btnEntrar
            // 
            btnEntrar.Location = new Point(181, 185);
            btnEntrar.Margin = new Padding(4, 3, 4, 3);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(88, 27);
            btnEntrar.TabIndex = 1;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // txtApelido
            // 
            txtApelido.Location = new Point(13, 122);
            txtApelido.Margin = new Padding(4, 3, 4, 3);
            txtApelido.Name = "txtApelido";
            txtApelido.Size = new Size(249, 23);
            txtApelido.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(12, 94);
            label1.Name = "label1";
            label1.Size = new Size(65, 25);
            label1.TabIndex = 2;
            label1.Text = "Nome:";
            // 
            // TitleBar
            // 
            TitleBar.Controls.Add(Minimize);
            TitleBar.Controls.Add(Maximize);
            TitleBar.Controls.Add(Close);
            TitleBar.Location = new Point(0, 0);
            TitleBar.Name = "TitleBar";
            TitleBar.Size = new Size(282, 28);
            TitleBar.TabIndex = 3;
            TitleBar.MouseDown += TitleBar_MouseDown;
            // 
            // Minimize
            // 
            Minimize.Location = new Point(201, 3);
            Minimize.Name = "Minimize";
            Minimize.Size = new Size(22, 22);
            Minimize.TabIndex = 2;
            Minimize.TabStop = false;
            // 
            // Maximize
            // 
            Maximize.Location = new Point(229, 3);
            Maximize.Name = "Maximize";
            Maximize.Size = new Size(22, 22);
            Maximize.TabIndex = 1;
            Maximize.TabStop = false;
            // 
            // Close
            // 
            Close.Location = new Point(257, 3);
            Close.Name = "Close";
            Close.Size = new Size(22, 22);
            Close.TabIndex = 0;
            Close.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(282, 224);
            Controls.Add(TitleBar);
            Controls.Add(label1);
            Controls.Add(btnEntrar);
            Controls.Add(txtApelido);
            FormBorderStyle = FormBorderStyle.None;
            MaximumSize = new Size(947, 547);
            Name = "LoginForm";
            Text = "Login";
            TitleBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Minimize).EndInit();
            ((System.ComponentModel.ISupportInitialize)Maximize).EndInit();
            ((System.ComponentModel.ISupportInitialize)Close).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEntrar;
        private TextBox txtApelido;
        private Label label1;
        private Panel TitleBar;
        private PictureBox Minimize;
        private PictureBox Maximize;
        private PictureBox Close;
    }
}