namespace MiRuta
{
    partial class HomeScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeScreen));
            label5 = new Label();
            pictureBox1 = new PictureBox();
            panelContenedor = new Panel();
            panelCont = new Panel();
            lblMin = new Label();
            lblClose = new Label();
            panelMenuAdmin = new Panel();
            panel8 = new Panel();
            panel7 = new Panel();
            btnCerrar = new Button();
            btnConfi = new Button();
            panel6 = new Panel();
            btnUsuario = new Button();
            panel5 = new Panel();
            panel4 = new Panel();
            btnRutas = new Button();
            btnUnidades = new Button();
            panel3 = new Panel();
            panel2 = new Panel();
            btnMonitoreo = new Button();
            btnInicio = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelContenedor.SuspendLayout();
            panelMenuAdmin.SuspendLayout();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(61, 21);
            label5.Name = "label5";
            label5.Size = new Size(87, 17);
            label5.TabIndex = 10;
            label5.Text = "MI RUTA APP";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(10, 10);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(45, 45);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panelContenedor
            // 
            panelContenedor.BackColor = Color.White;
            panelContenedor.Controls.Add(panelCont);
            panelContenedor.Controls.Add(lblMin);
            panelContenedor.Controls.Add(lblClose);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(190, 0);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(710, 600);
            panelContenedor.TabIndex = 3;
            panelContenedor.Paint += panelContenedor_Paint;
            // 
            // panelCont
            // 
            panelCont.BackColor = Color.White;
            panelCont.Location = new Point(9, 38);
            panelCont.Name = "panelCont";
            panelCont.Size = new Size(689, 550);
            panelCont.TabIndex = 12;
            panelCont.Paint += panel9_Paint;
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Cursor = Cursors.Hand;
            lblMin.Font = new Font("Segoe UI Variable Display", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMin.ForeColor = Color.Black;
            lblMin.Location = new Point(641, 4);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(26, 36);
            lblMin.TabIndex = 10;
            lblMin.Text = "-";
            lblMin.Click += lblMin_Click;
            // 
            // lblClose
            // 
            lblClose.AutoSize = true;
            lblClose.Cursor = Cursors.Hand;
            lblClose.Font = new Font("Segoe UI Variable Display", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClose.ForeColor = Color.Black;
            lblClose.Location = new Point(673, 9);
            lblClose.Name = "lblClose";
            lblClose.Size = new Size(25, 26);
            lblClose.TabIndex = 5;
            lblClose.Text = "X";
            lblClose.Click += lblClose_Click;
            // 
            // panelMenuAdmin
            // 
            panelMenuAdmin.BackColor = Color.FromArgb(18, 67, 162);
            panelMenuAdmin.Controls.Add(panel8);
            panelMenuAdmin.Controls.Add(panel7);
            panelMenuAdmin.Controls.Add(btnCerrar);
            panelMenuAdmin.Controls.Add(btnConfi);
            panelMenuAdmin.Controls.Add(panel6);
            panelMenuAdmin.Controls.Add(btnUsuario);
            panelMenuAdmin.Controls.Add(panel5);
            panelMenuAdmin.Controls.Add(panel4);
            panelMenuAdmin.Controls.Add(btnRutas);
            panelMenuAdmin.Controls.Add(btnUnidades);
            panelMenuAdmin.Controls.Add(panel3);
            panelMenuAdmin.Controls.Add(panel2);
            panelMenuAdmin.Controls.Add(btnMonitoreo);
            panelMenuAdmin.Controls.Add(btnInicio);
            panelMenuAdmin.Controls.Add(label5);
            panelMenuAdmin.Controls.Add(pictureBox1);
            panelMenuAdmin.Dock = DockStyle.Left;
            panelMenuAdmin.Location = new Point(0, 0);
            panelMenuAdmin.Name = "panelMenuAdmin";
            panelMenuAdmin.Size = new Size(190, 600);
            panelMenuAdmin.TabIndex = 2;
            panelMenuAdmin.Paint += panel1_Paint;
            // 
            // panel8
            // 
            panel8.BackColor = Color.FromArgb(238, 131, 40);
            panel8.Location = new Point(4, 557);
            panel8.Name = "panel8";
            panel8.Size = new Size(5, 31);
            panel8.TabIndex = 22;
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(238, 131, 40);
            panel7.Location = new Point(0, 365);
            panel7.Name = "panel7";
            panel7.Size = new Size(5, 31);
            panel7.TabIndex = 20;
            panel7.Paint += panel7_Paint;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.Transparent;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatAppearance.MouseOverBackColor = Color.OrangeRed;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Image = (Image)resources.GetObject("btnCerrar.Image");
            btnCerrar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCerrar.Location = new Point(10, 557);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(174, 31);
            btnCerrar.TabIndex = 21;
            btnCerrar.Text = "    Cerra Sesión";
            btnCerrar.TextAlign = ContentAlignment.MiddleLeft;
            btnCerrar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnConfi
            // 
            btnConfi.BackColor = Color.Transparent;
            btnConfi.Cursor = Cursors.Hand;
            btnConfi.FlatAppearance.BorderSize = 0;
            btnConfi.FlatAppearance.MouseOverBackColor = Color.OrangeRed;
            btnConfi.FlatStyle = FlatStyle.Flat;
            btnConfi.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold);
            btnConfi.ForeColor = Color.White;
            btnConfi.Image = (Image)resources.GetObject("btnConfi.Image");
            btnConfi.ImageAlign = ContentAlignment.MiddleLeft;
            btnConfi.Location = new Point(10, 365);
            btnConfi.Name = "btnConfi";
            btnConfi.Size = new Size(174, 31);
            btnConfi.TabIndex = 19;
            btnConfi.Text = "    Configuracion";
            btnConfi.TextAlign = ContentAlignment.MiddleLeft;
            btnConfi.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnConfi.UseVisualStyleBackColor = false;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(238, 131, 40);
            panel6.Location = new Point(0, 328);
            panel6.Name = "panel6";
            panel6.Size = new Size(5, 31);
            panel6.TabIndex = 18;
            // 
            // btnUsuario
            // 
            btnUsuario.BackColor = Color.Transparent;
            btnUsuario.Cursor = Cursors.Hand;
            btnUsuario.FlatAppearance.BorderSize = 0;
            btnUsuario.FlatAppearance.MouseOverBackColor = Color.OrangeRed;
            btnUsuario.FlatStyle = FlatStyle.Flat;
            btnUsuario.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold);
            btnUsuario.ForeColor = Color.White;
            btnUsuario.Image = (Image)resources.GetObject("btnUsuario.Image");
            btnUsuario.ImageAlign = ContentAlignment.MiddleLeft;
            btnUsuario.Location = new Point(10, 328);
            btnUsuario.Name = "btnUsuario";
            btnUsuario.Size = new Size(174, 31);
            btnUsuario.TabIndex = 17;
            btnUsuario.Text = "    Personal";
            btnUsuario.TextAlign = ContentAlignment.MiddleLeft;
            btnUsuario.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUsuario.UseVisualStyleBackColor = false;
            btnUsuario.Click += btnUsuario_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(238, 131, 40);
            panel5.Location = new Point(0, 291);
            panel5.Name = "panel5";
            panel5.Size = new Size(5, 31);
            panel5.TabIndex = 14;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(238, 131, 40);
            panel4.Location = new Point(0, 254);
            panel4.Name = "panel4";
            panel4.Size = new Size(5, 31);
            panel4.TabIndex = 16;
            // 
            // btnRutas
            // 
            btnRutas.BackColor = Color.Transparent;
            btnRutas.Cursor = Cursors.Hand;
            btnRutas.FlatAppearance.BorderSize = 0;
            btnRutas.FlatAppearance.MouseOverBackColor = Color.OrangeRed;
            btnRutas.FlatStyle = FlatStyle.Flat;
            btnRutas.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold);
            btnRutas.ForeColor = Color.White;
            btnRutas.Image = (Image)resources.GetObject("btnRutas.Image");
            btnRutas.ImageAlign = ContentAlignment.MiddleLeft;
            btnRutas.Location = new Point(10, 291);
            btnRutas.Name = "btnRutas";
            btnRutas.Size = new Size(174, 31);
            btnRutas.TabIndex = 13;
            btnRutas.Text = "    Rutas y Tiempos";
            btnRutas.TextAlign = ContentAlignment.MiddleLeft;
            btnRutas.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRutas.UseVisualStyleBackColor = false;
            btnRutas.Click += btnRutas_Click;
            // 
            // btnUnidades
            // 
            btnUnidades.BackColor = Color.Transparent;
            btnUnidades.Cursor = Cursors.Hand;
            btnUnidades.FlatAppearance.BorderSize = 0;
            btnUnidades.FlatAppearance.MouseOverBackColor = Color.OrangeRed;
            btnUnidades.FlatStyle = FlatStyle.Flat;
            btnUnidades.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold);
            btnUnidades.ForeColor = Color.White;
            btnUnidades.Image = (Image)resources.GetObject("btnUnidades.Image");
            btnUnidades.ImageAlign = ContentAlignment.MiddleLeft;
            btnUnidades.Location = new Point(10, 254);
            btnUnidades.Name = "btnUnidades";
            btnUnidades.Size = new Size(174, 31);
            btnUnidades.TabIndex = 15;
            btnUnidades.Text = "    Gestion de Unidades";
            btnUnidades.TextAlign = ContentAlignment.MiddleLeft;
            btnUnidades.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUnidades.UseVisualStyleBackColor = false;
            btnUnidades.Click += btnUnidades_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(238, 131, 40);
            panel3.Location = new Point(0, 217);
            panel3.Name = "panel3";
            panel3.Size = new Size(5, 31);
            panel3.TabIndex = 14;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(238, 131, 40);
            panel2.Location = new Point(0, 180);
            panel2.Name = "panel2";
            panel2.Size = new Size(5, 31);
            panel2.TabIndex = 12;
            // 
            // btnMonitoreo
            // 
            btnMonitoreo.BackColor = Color.Transparent;
            btnMonitoreo.Cursor = Cursors.Hand;
            btnMonitoreo.FlatAppearance.BorderSize = 0;
            btnMonitoreo.FlatAppearance.MouseOverBackColor = Color.OrangeRed;
            btnMonitoreo.FlatStyle = FlatStyle.Flat;
            btnMonitoreo.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold);
            btnMonitoreo.ForeColor = Color.White;
            btnMonitoreo.Image = (Image)resources.GetObject("btnMonitoreo.Image");
            btnMonitoreo.ImageAlign = ContentAlignment.MiddleLeft;
            btnMonitoreo.Location = new Point(10, 217);
            btnMonitoreo.Name = "btnMonitoreo";
            btnMonitoreo.Size = new Size(174, 31);
            btnMonitoreo.TabIndex = 13;
            btnMonitoreo.Text = "  Monitoreo en Vivo";
            btnMonitoreo.TextAlign = ContentAlignment.MiddleLeft;
            btnMonitoreo.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMonitoreo.UseVisualStyleBackColor = false;
            // 
            // btnInicio
            // 
            btnInicio.BackColor = Color.Transparent;
            btnInicio.Cursor = Cursors.Hand;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatAppearance.MouseOverBackColor = Color.OrangeRed;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold);
            btnInicio.ForeColor = Color.White;
            btnInicio.Image = (Image)resources.GetObject("btnInicio.Image");
            btnInicio.ImageAlign = ContentAlignment.MiddleLeft;
            btnInicio.Location = new Point(10, 180);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(174, 31);
            btnInicio.TabIndex = 11;
            btnInicio.Text = "    Inicio";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInicio.UseVisualStyleBackColor = false;
            btnInicio.Click += btnInicio_Click;
            // 
            // HomeScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(panelContenedor);
            Controls.Add(panelMenuAdmin);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "HomeScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HomeScreen";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelContenedor.ResumeLayout(false);
            panelContenedor.PerformLayout();
            panelMenuAdmin.ResumeLayout(false);
            panelMenuAdmin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label5;
        private PictureBox pictureBox1;
        private Label lblClose;
        private Panel panelMenuAdmin;
        private Label lblMin;
        private Button btnInicio;
        private Panel panel2;
        private Panel panel3;
        private Button btnMonitoreo;
        private Panel panel5;
        private Panel panel4;
        private Button btnRutas;
        private Button btnUnidades;
        private Panel panel7;
        private Button btnConfi;
        private Panel panel6;
        private Button btnUsuario;
        private Panel panel8;
        private Button btnCerrar;
        private Panel panelCont;
        private Panel panelContenedor;
    }
}