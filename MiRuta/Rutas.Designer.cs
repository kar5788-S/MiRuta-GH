namespace MiRuta
{
    partial class Rutas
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
            txtDelete = new TextBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnSelect = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label1 = new Label();
            btnAdd = new Button();
            dgvRutas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvRutas).BeginInit();
            SuspendLayout();
            // 
            // txtDelete
            // 
            txtDelete.Location = new Point(20, 130);
            txtDelete.Name = "txtDelete";
            txtDelete.Size = new Size(74, 23);
            txtDelete.TabIndex = 30;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(64, 64, 64);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(583, 81);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 34);
            btnSearch.TabIndex = 29;
            btnSearch.Text = "Buscar";
            btnSearch.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(20, 87);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(557, 23);
            txtSearch.TabIndex = 28;
            // 
            // btnSelect
            // 
            btnSelect.BackColor = Color.DarkBlue;
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.FlatStyle = FlatStyle.Flat;
            btnSelect.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSelect.ForeColor = Color.White;
            btnSelect.Location = new Point(481, 504);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(196, 34);
            btnSelect.TabIndex = 27;
            btnSelect.Text = "Ver todas las Rutas";
            btnSelect.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSelect.UseVisualStyleBackColor = false;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DarkBlue;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(20, 504);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(196, 34);
            btnUpdate.TabIndex = 26;
            btnUpdate.Text = "Actualizar";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkBlue;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(105, 124);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(181, 34);
            btnDelete.TabIndex = 25;
            btnDelete.Text = "Eliminar";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(363, 36);
            label1.TabIndex = 22;
            label1.Text = "Gestion de Rutas y Tiempos";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.OrangeRed;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(537, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 34);
            btnAdd.TabIndex = 24;
            btnAdd.Text = "Nueva Ruta";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvRutas
            // 
            dgvRutas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRutas.Location = new Point(20, 164);
            dgvRutas.Name = "dgvRutas";
            dgvRutas.Size = new Size(657, 334);
            dgvRutas.TabIndex = 23;
            // 
            // Rutas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(689, 550);
            Controls.Add(txtDelete);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnSelect);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(label1);
            Controls.Add(btnAdd);
            Controls.Add(dgvRutas);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Rutas";
            Text = "Rutas";
            ((System.ComponentModel.ISupportInitialize)dgvRutas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDelete;
        private Button btnSearch;
        private TextBox txtSearch;
        private Button btnSelect;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label1;
        private Button btnAdd;
        private DataGridView dgvRutas;
    }
}