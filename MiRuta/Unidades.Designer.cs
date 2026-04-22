namespace MiRuta
{
    partial class Unidades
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Unidades));
            btnAdd = new Button();
            dgvUnidades = new DataGridView();
            label1 = new Label();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnSelect = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            txtDelete = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUnidades).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.OrangeRed;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Image = (Image)resources.GetObject("btnAdd.Image");
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(460, 28);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(217, 34);
            btnAdd.TabIndex = 15;
            btnAdd.Text = "Agregar nueva unidad";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvUnidades
            // 
            dgvUnidades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUnidades.Location = new Point(12, 187);
            dgvUnidades.Name = "dgvUnidades";
            dgvUnidades.Size = new Size(665, 311);
            dgvUnidades.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 28);
            label1.Name = "label1";
            label1.Size = new Size(274, 36);
            label1.TabIndex = 4;
            label1.Text = "Gestion de Unidades";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.DarkBlue;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(105, 147);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(181, 34);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Eliminar una unidad";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DarkBlue;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(279, 504);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(196, 34);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Actualizar una unidad";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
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
            btnSelect.TabIndex = 18;
            btnSelect.Text = "Ver todas las unidades";
            btnSelect.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSelect.UseVisualStyleBackColor = false;
            btnSelect.Click += btnSelect_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 107);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(565, 23);
            txtSearch.TabIndex = 19;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(64, 64, 64);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Variable Display", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(583, 98);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 34);
            btnSearch.TabIndex = 20;
            btnSearch.Text = "Buscar";
            btnSearch.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtDelete
            // 
            txtDelete.Location = new Point(12, 153);
            txtDelete.Name = "txtDelete";
            txtDelete.Size = new Size(82, 23);
            txtDelete.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Variable Display Semib", 10F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(12, 64);
            label2.Name = "label2";
            label2.Size = new Size(342, 19);
            label2.TabIndex = 22;
            label2.Text = "Administracion y monitoreo de tu flota en tiempo real.";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Unidades
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(689, 550);
            Controls.Add(label2);
            Controls.Add(txtDelete);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnSelect);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(label1);
            Controls.Add(btnAdd);
            Controls.Add(dgvUnidades);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Unidades";
            Text = "Rutas";
            Load += Unidades_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUnidades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnAdd;
        private DataGridView dgvUnidades;
        private Label label1;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnSelect;
        private TextBox txtSearch;
        private Button btnSearch;
        private TextBox txtDelete;
        private Label label2;
    }
}