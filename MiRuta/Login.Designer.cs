namespace MiRuta
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            panel2 = new Panel();
            btnRegistro = new Button();
            txtContraLogin = new TextBox();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            lblOlvideContra = new Label();
            btnAcceder = new Button();
            label1 = new Label();
            lblClose = new Label();
            label3 = new Label();
            txtUserLogin = new TextBox();
            label2 = new Label();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(btnRegistro);
            panel2.Controls.Add(txtContraLogin);
            panel2.Controls.Add(panel1);
            panel2.Controls.Add(lblOlvideContra);
            panel2.Controls.Add(btnAcceder);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lblClose);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txtUserLogin);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.RightToLeft = RightToLeft.Yes;
            panel2.Size = new Size(600, 367);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // btnRegistro
            // 
            btnRegistro.BackColor = Color.Transparent;
            btnRegistro.Cursor = Cursors.Hand;
            btnRegistro.FlatAppearance.BorderSize = 0;
            btnRegistro.FlatStyle = FlatStyle.Flat;
            btnRegistro.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistro.ForeColor = Color.FromArgb(238, 131, 40);
            btnRegistro.Location = new Point(206, 280);
            btnRegistro.Name = "btnRegistro";
            btnRegistro.RightToLeft = RightToLeft.No;
            btnRegistro.Size = new Size(323, 34);
            btnRegistro.TabIndex = 13;
            btnRegistro.Text = "Registrarse";
            btnRegistro.UseVisualStyleBackColor = false;
            // 
            // txtContraLogin
            // 
            txtContraLogin.Cursor = Cursors.IBeam;
            txtContraLogin.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Bold);
            txtContraLogin.ForeColor = SystemColors.WindowFrame;
            txtContraLogin.Location = new Point(206, 182);
            txtContraLogin.Name = "txtContraLogin";
            txtContraLogin.PasswordChar = '•';
            txtContraLogin.RightToLeft = RightToLeft.No;
            txtContraLogin.Size = new Size(323, 23);
            txtContraLogin.TabIndex = 12;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(18, 67, 162);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label5);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(136, 367);
            panel1.TabIndex = 11;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(25, 119);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(83, 83);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Variable Display", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(23, 205);
            label5.Name = "label5";
            label5.Size = new Size(89, 26);
            label5.TabIndex = 10;
            label5.Text = "MI RUTA";
            label5.Click += label5_Click;
            // 
            // lblOlvideContra
            // 
            lblOlvideContra.AutoSize = true;
            lblOlvideContra.Cursor = Cursors.Hand;
            lblOlvideContra.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Bold);
            lblOlvideContra.ForeColor = Color.FromArgb(238, 131, 40);
            lblOlvideContra.Location = new Point(292, 321);
            lblOlvideContra.Name = "lblOlvideContra";
            lblOlvideContra.Size = new Size(152, 16);
            lblOlvideContra.TabIndex = 9;
            lblOlvideContra.Text = "?Olvidaste tu contraseña¿";
            lblOlvideContra.Click += lblOlvideContra_Click;
            // 
            // btnAcceder
            // 
            btnAcceder.BackColor = Color.FromArgb(238, 131, 40);
            btnAcceder.Cursor = Cursors.Hand;
            btnAcceder.FlatAppearance.BorderSize = 0;
            btnAcceder.FlatStyle = FlatStyle.Flat;
            btnAcceder.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAcceder.ForeColor = Color.White;
            btnAcceder.Location = new Point(206, 239);
            btnAcceder.Name = "btnAcceder";
            btnAcceder.RightToLeft = RightToLeft.No;
            btnAcceder.Size = new Size(323, 34);
            btnAcceder.TabIndex = 8;
            btnAcceder.Text = "ACCEDER";
            btnAcceder.UseVisualStyleBackColor = false;
            btnAcceder.Click += btnAcceder_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.WindowFrame;
            label1.Location = new Point(206, 162);
            label1.Name = "label1";
            label1.Size = new Size(78, 17);
            label1.TabIndex = 7;
            label1.Text = "Contraseña";
            // 
            // lblClose
            // 
            lblClose.AutoSize = true;
            lblClose.Cursor = Cursors.Hand;
            lblClose.Font = new Font("Segoe UI Variable Display", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClose.ForeColor = Color.Black;
            lblClose.Location = new Point(563, 9);
            lblClose.Name = "lblClose";
            lblClose.Size = new Size(25, 26);
            lblClose.TabIndex = 5;
            lblClose.Text = "X";
            lblClose.Click += lblClose_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.WindowFrame;
            label3.Location = new Point(206, 112);
            label3.Name = "label3";
            label3.Size = new Size(55, 17);
            label3.TabIndex = 4;
            label3.Text = "Usuario";
            label3.Click += label3_Click;
            // 
            // txtUserLogin
            // 
            txtUserLogin.Cursor = Cursors.IBeam;
            txtUserLogin.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Bold);
            txtUserLogin.ForeColor = SystemColors.WindowFrame;
            txtUserLogin.Location = new Point(206, 132);
            txtUserLogin.Name = "txtUserLogin";
            txtUserLogin.RightToLeft = RightToLeft.No;
            txtUserLogin.Size = new Size(323, 23);
            txtUserLogin.TabIndex = 3;
            txtUserLogin.TextChanged += txtUserLogin_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(238, 131, 40);
            label2.Location = new Point(272, 59);
            label2.Name = "label2";
            label2.Size = new Size(195, 32);
            label2.TabIndex = 1;
            label2.Text = "INICIAR SESIÓN";
            label2.Click += label2_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 367);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Label label2;
        private TextBox txtUserLogin;
        private Label label3;
        private Label lblClose;
        private Label label1;
        private Button btnAcceder;
        private Label lblOlvideContra;
        private Label label5;
        private PictureBox pictureBox1;
        private Panel panel1;
        private TextBox txtContraLogin;
        private Button btnRegistro;
    }
}
