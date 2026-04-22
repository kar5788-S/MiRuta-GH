namespace MiRuta
{
    partial class Inicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inicio));
            label1 = new Label();
            btnAdd = new Button();
            dgvInicio = new DataGridView();
            btnVer = new Button();
            btnMoniter = new Button();
            pnlAct = new Panel();
            lblAct = new Label();
            label2 = new Label();
            pnlMan = new Panel();
            lblMan = new Label();
            label3 = new Label();
            pnlTur = new Panel();
            lblTur = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvInicio).BeginInit();
            pnlAct.SuspendLayout();
            pnlMan.SuspendLayout();
            pnlTur.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 19);
            label1.Name = "label1";
            label1.Size = new Size(168, 36);
            label1.TabIndex = 23;
            label1.Text = "Hola, Admin";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(238, 131, 40);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Image = (Image)resources.GetObject("btnAdd.Image");
            btnAdd.ImageAlign = ContentAlignment.TopLeft;
            btnAdd.Location = new Point(123, 176);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(205, 34);
            btnAdd.TabIndex = 25;
            btnAdd.Text = "Registrar Checada Manual";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvInicio
            // 
            dgvInicio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInicio.Location = new Point(12, 221);
            dgvInicio.Name = "dgvInicio";
            dgvInicio.Size = new Size(665, 187);
            dgvInicio.TabIndex = 24;
            dgvInicio.CellContentClick += dgvInicio_CellContentClick;
            // 
            // btnVer
            // 
            btnVer.BackColor = Color.FromArgb(18, 67, 162);
            btnVer.Cursor = Cursors.Hand;
            btnVer.FlatAppearance.BorderSize = 0;
            btnVer.FlatStyle = FlatStyle.Flat;
            btnVer.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVer.ForeColor = Color.White;
            btnVer.Image = (Image)resources.GetObject("btnVer.Image");
            btnVer.Location = new Point(347, 176);
            btnVer.Name = "btnVer";
            btnVer.Size = new Size(203, 34);
            btnVer.TabIndex = 27;
            btnVer.Text = "  Ver Mapa de Rutas";
            btnVer.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnVer.UseVisualStyleBackColor = false;
            // 
            // btnMoniter
            // 
            btnMoniter.BackColor = Color.FromArgb(238, 131, 40);
            btnMoniter.Cursor = Cursors.Hand;
            btnMoniter.FlatAppearance.BorderSize = 0;
            btnMoniter.FlatStyle = FlatStyle.Flat;
            btnMoniter.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMoniter.ForeColor = Color.White;
            btnMoniter.Location = new Point(481, 504);
            btnMoniter.Name = "btnMoniter";
            btnMoniter.Size = new Size(196, 34);
            btnMoniter.TabIndex = 28;
            btnMoniter.Text = "Monitoreo en Vivo";
            btnMoniter.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMoniter.UseVisualStyleBackColor = false;
            btnMoniter.Click += btnMoniter_Click;
            // 
            // pnlAct
            // 
            pnlAct.BackColor = Color.FromArgb(18, 67, 162);
            pnlAct.Controls.Add(lblAct);
            pnlAct.Controls.Add(label2);
            pnlAct.Location = new Point(12, 66);
            pnlAct.Name = "pnlAct";
            pnlAct.Size = new Size(200, 100);
            pnlAct.TabIndex = 29;
            pnlAct.Paint += panel1_Paint;
            // 
            // lblAct
            // 
            lblAct.AutoSize = true;
            lblAct.Font = new Font("Segoe UI Variable Display", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAct.ForeColor = Color.White;
            lblAct.Location = new Point(61, 42);
            lblAct.Name = "lblAct";
            lblAct.Size = new Size(71, 36);
            lblAct.TabIndex = 32;
            lblAct.Text = "0 / 0";
            lblAct.TextAlign = ContentAlignment.MiddleCenter;
            lblAct.Click += label6_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(30, 13);
            label2.Name = "label2";
            label2.Size = new Size(133, 20);
            label2.TabIndex = 31;
            label2.Text = "Unidades Activas:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMan
            // 
            pnlMan.BackColor = Color.FromArgb(238, 131, 40);
            pnlMan.Controls.Add(lblMan);
            pnlMan.Controls.Add(label3);
            pnlMan.Location = new Point(229, 66);
            pnlMan.Name = "pnlMan";
            pnlMan.Size = new Size(232, 100);
            pnlMan.TabIndex = 30;
            // 
            // lblMan
            // 
            lblMan.AutoSize = true;
            lblMan.Font = new Font("Segoe UI Variable Display", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMan.ForeColor = Color.White;
            lblMan.Location = new Point(82, 42);
            lblMan.Name = "lblMan";
            lblMan.Size = new Size(71, 36);
            lblMan.TabIndex = 33;
            lblMan.Text = "0 / 0";
            lblMan.TextAlign = ContentAlignment.MiddleCenter;
            lblMan.Click += label7_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(8, 13);
            label3.Name = "label3";
            label3.Size = new Size(211, 20);
            label3.TabIndex = 32;
            label3.Text = "Unidades en Mantenimiento:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTur
            // 
            pnlTur.BackColor = Color.FromArgb(18, 67, 162);
            pnlTur.Controls.Add(lblTur);
            pnlTur.Controls.Add(label4);
            pnlTur.Location = new Point(477, 66);
            pnlTur.Name = "pnlTur";
            pnlTur.Size = new Size(200, 100);
            pnlTur.TabIndex = 30;
            // 
            // lblTur
            // 
            lblTur.AutoSize = true;
            lblTur.BackColor = Color.Transparent;
            lblTur.Font = new Font("Segoe UI Variable Display", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTur.ForeColor = Color.White;
            lblTur.Location = new Point(68, 42);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(71, 36);
            lblTur.TabIndex = 34;
            lblTur.Text = "0 / 0";
            lblTur.TextAlign = ContentAlignment.MiddleCenter;
            lblTur.Click += label8_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(27, 13);
            label4.Name = "label4";
            label4.Size = new Size(144, 20);
            label4.TabIndex = 33;
            label4.Text = "Choferes en Turno:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Inicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(689, 550);
            Controls.Add(pnlTur);
            Controls.Add(pnlMan);
            Controls.Add(pnlAct);
            Controls.Add(btnMoniter);
            Controls.Add(btnVer);
            Controls.Add(label1);
            Controls.Add(btnAdd);
            Controls.Add(dgvInicio);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Inicio";
            Text = "Inicio";
            Load += Inicio_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInicio).EndInit();
            pnlAct.ResumeLayout(false);
            pnlAct.PerformLayout();
            pnlMan.ResumeLayout(false);
            pnlMan.PerformLayout();
            pnlTur.ResumeLayout(false);
            pnlTur.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private TextBox txtDelete;
        private Button btnSearch;
        private TextBox txtSearch;
        private Button btnSelect;
        private Button btnDelete;
        private Label label1;
        private Button btnAdd;
        private DataGridView dgvInicio;
        private Button btnVer;
        private Button btnMoniter;
        private Panel pnlAct;
        private Panel pnlMan;
        private Panel pnlTur;
        private Label label3;
        private Label label4;
        private Label lblAct;
        private Label lblMan;
        private Label lblTur;
    }
}