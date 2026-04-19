namespace MiRuta
{
    partial class Personal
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
            label1 = new Label();
            button1 = new Button();
            btnbaja = new Button();
            btnactu = new Button();
            dgvPersonal = new DataGridView();
            textBox1 = new TextBox();
            btnempleado = new Button();
            textBox2 = new TextBox();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPersonal).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(4, 5);
            label1.Name = "label1";
            label1.Size = new Size(245, 32);
            label1.TabIndex = 0;
            label1.Text = "Gestion de personal ";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 128, 0);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Variable Display", 10F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(465, 86);
            button1.Name = "button1";
            button1.Size = new Size(212, 35);
            button1.TabIndex = 1;
            button1.Text = "Agregar Nuevo Empleado";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnbaja
            // 
            btnbaja.BackColor = Color.DarkBlue;
            btnbaja.Font = new Font("Segoe UI Variable Display", 10F, FontStyle.Bold);
            btnbaja.ForeColor = SystemColors.ControlLightLight;
            btnbaja.Location = new Point(153, 86);
            btnbaja.Name = "btnbaja";
            btnbaja.Size = new Size(162, 35);
            btnbaja.TabIndex = 2;
            btnbaja.Text = "Baja de  Empleado";
            btnbaja.UseVisualStyleBackColor = false;
            // 
            // btnactu
            // 
            btnactu.BackColor = Color.MidnightBlue;
            btnactu.FlatStyle = FlatStyle.Flat;
            btnactu.Font = new Font("Segoe UI Variable Display", 10F, FontStyle.Bold);
            btnactu.ForeColor = SystemColors.ControlLightLight;
            btnactu.Location = new Point(270, 503);
            btnactu.Name = "btnactu";
            btnactu.Size = new Size(239, 35);
            btnactu.TabIndex = 3;
            btnactu.Text = "Actualizar Datos del Empleado";
            btnactu.UseVisualStyleBackColor = false;
            btnactu.Click += btnactu_Click;
            // 
            // dgvPersonal
            // 
            dgvPersonal.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonal.Location = new Point(12, 127);
            dgvPersonal.Name = "dgvPersonal";
            dgvPersonal.RowHeadersWidth = 51;
            dgvPersonal.Size = new Size(665, 370);
            dgvPersonal.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 57);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(563, 23);
            textBox1.TabIndex = 6;
            // 
            // btnempleado
            // 
            btnempleado.BackColor = Color.DarkBlue;
            btnempleado.FlatStyle = FlatStyle.Flat;
            btnempleado.Font = new Font("Segoe UI Variable Display", 10F, FontStyle.Bold);
            btnempleado.ForeColor = SystemColors.ControlLightLight;
            btnempleado.Location = new Point(515, 503);
            btnempleado.Name = "btnempleado";
            btnempleado.Size = new Size(162, 35);
            btnempleado.TabIndex = 8;
            btnempleado.Text = "Empleados";
            btnempleado.UseVisualStyleBackColor = false;
            btnempleado.Click += btnempleado_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 93);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(135, 23);
            textBox2.TabIndex = 9;
            // 
            // button2
            // 
            button2.BackColor = Color.Black;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Variable Display", 10F, FontStyle.Bold);
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(581, 53);
            button2.Name = "button2";
            button2.Size = new Size(96, 28);
            button2.TabIndex = 10;
            button2.Text = "Buscar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // Personal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(689, 550);
            Controls.Add(button2);
            Controls.Add(textBox2);
            Controls.Add(btnempleado);
            Controls.Add(textBox1);
            Controls.Add(dgvPersonal);
            Controls.Add(btnactu);
            Controls.Add(btnbaja);
            Controls.Add(button1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Personal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal";
            Load += Personal_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPersonal).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button btnbaja;
        private Button btnactu;
        private DataGridView dgvPersonal;
        private TextBox textBox1;
        private Button btnempleado;
        private TextBox textBox2;
        private Button button2;
    }
}