namespace MiRuta
{
    partial class addUnidades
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
            txtModel = new TextBox();
            label3 = new Label();
            txtPlaca = new TextBox();
            label2 = new Label();
            label4 = new Label();
            txtCapacidad = new TextBox();
            label6 = new Label();
            txtIdRuta = new TextBox();
            btnAdd = new Button();
            lblClose = new Label();
            txtEstatus = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.WindowFrame;
            label1.Location = new Point(10, 90);
            label1.Name = "label1";
            label1.Size = new Size(55, 17);
            label1.TabIndex = 11;
            label1.Text = "Modelo";
            // 
            // txtModel
            // 
            txtModel.AcceptsReturn = true;
            txtModel.Cursor = Cursors.IBeam;
            txtModel.Location = new Point(10, 110);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(323, 23);
            txtModel.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.WindowFrame;
            label3.Location = new Point(10, 40);
            label3.Name = "label3";
            label3.Size = new Size(41, 17);
            label3.TabIndex = 9;
            label3.Text = "Placa";
            // 
            // txtPlaca
            // 
            txtPlaca.Cursor = Cursors.IBeam;
            txtPlaca.Location = new Point(10, 60);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(323, 23);
            txtPlaca.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.WindowFrame;
            label2.Location = new Point(10, 188);
            label2.Name = "label2";
            label2.Size = new Size(52, 17);
            label2.TabIndex = 15;
            label2.Text = "Estatus";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.WindowFrame;
            label4.Location = new Point(10, 138);
            label4.Name = "label4";
            label4.Size = new Size(73, 17);
            label4.TabIndex = 13;
            label4.Text = "Capacidad";
            // 
            // txtCapacidad
            // 
            txtCapacidad.Cursor = Cursors.IBeam;
            txtCapacidad.Location = new Point(10, 158);
            txtCapacidad.Name = "txtCapacidad";
            txtCapacidad.Size = new Size(323, 23);
            txtCapacidad.TabIndex = 12;
            txtCapacidad.TextChanged += txtCapacidad_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Variable Display", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.WindowFrame;
            label6.Location = new Point(10, 239);
            label6.Name = "label6";
            label6.Size = new Size(52, 17);
            label6.TabIndex = 17;
            label6.Text = "ID Ruta";
            // 
            // txtIdRuta
            // 
            txtIdRuta.Cursor = Cursors.IBeam;
            txtIdRuta.Location = new Point(10, 259);
            txtIdRuta.Name = "txtIdRuta";
            txtIdRuta.Size = new Size(323, 23);
            txtIdRuta.TabIndex = 16;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkBlue;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(218, 288);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(115, 34);
            btnAdd.TabIndex = 19;
            btnAdd.Text = "Agregar";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblClose
            // 
            lblClose.AutoSize = true;
            lblClose.Cursor = Cursors.Hand;
            lblClose.Font = new Font("Segoe UI Variable Display", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClose.ForeColor = Color.Black;
            lblClose.Location = new Point(308, 9);
            lblClose.Name = "lblClose";
            lblClose.Size = new Size(25, 26);
            lblClose.TabIndex = 38;
            lblClose.Text = "X";
            lblClose.Click += lblClose_Click;
            // 
            // txtEstatus
            // 
            txtEstatus.Cursor = Cursors.IBeam;
            txtEstatus.Location = new Point(12, 211);
            txtEstatus.Name = "txtEstatus";
            txtEstatus.Size = new Size(323, 23);
            txtEstatus.TabIndex = 39;
            // 
            // addUnidades
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(345, 334);
            Controls.Add(txtEstatus);
            Controls.Add(lblClose);
            Controls.Add(btnAdd);
            Controls.Add(label6);
            Controls.Add(txtIdRuta);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(txtCapacidad);
            Controls.Add(label1);
            Controls.Add(txtModel);
            Controls.Add(label3);
            Controls.Add(txtPlaca);
            FormBorderStyle = FormBorderStyle.None;
            Name = "addUnidades";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "addUnidades";
            Load += addUnidades_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtModel;
        private Label label3;
        private TextBox txtPlaca;
        private Label label2;
        private Label label4;
        private TextBox txtCapacidad;
        private Label label6;
        private TextBox txtIdRuta;
        private Button btnAdd;
        private Label lblClose;
        private TextBox txtEstatus;
    }
}