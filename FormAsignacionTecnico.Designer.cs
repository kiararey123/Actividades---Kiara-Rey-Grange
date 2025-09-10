namespace WinForms_Actividad___Kiara_Rey_Grange
{
    partial class FormAsignacionTecnico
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
            dataGridView1 = new DataGridView();
            lblTecnico = new Label();
            cboTecnico = new ComboBox();
            btnAsignar = new Button();
            btnCancelar = new Button();
            ColID = new DataGridViewTextBoxColumn();
            ColDescripcion = new DataGridViewTextBoxColumn();
            colSector = new DataGridViewTextBoxColumn();
            colPrioridad = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            lbl_Casos = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ColID, ColDescripcion, colSector, colPrioridad, colEstado });
            dataGridView1.Location = new Point(21, 45);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(749, 232);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // lblTecnico
            // 
            lblTecnico.AutoSize = true;
            lblTecnico.Location = new Point(21, 301);
            lblTecnico.Name = "lblTecnico";
            lblTecnico.Size = new Size(124, 20);
            lblTecnico.TabIndex = 1;
            lblTecnico.Text = "Técnico asignado";
            lblTecnico.Click += lblTecnico_Click;
            // 
            // cboTecnico
            // 
            cboTecnico.FormattingEnabled = true;
            cboTecnico.Items.AddRange(new object[] { "nombre1", "nombre2", "nombre3" });
            cboTecnico.Location = new Point(21, 324);
            cboTecnico.Name = "cboTecnico";
            cboTecnico.Size = new Size(371, 28);
            cboTecnico.TabIndex = 3;
            cboTecnico.SelectedIndexChanged += cboTecnico_SelectedIndexChanged;
            // 
            // btnAsignar
            // 
            btnAsignar.Location = new Point(573, 363);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(97, 29);
            btnAsignar.TabIndex = 9;
            btnAsignar.Text = "Asignar";
            btnAsignar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(676, 363);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // ColID
            // 
            ColID.HeaderText = "ID";
            ColID.MinimumWidth = 6;
            ColID.Name = "ColID";
            ColID.Width = 80;
            // 
            // ColDescripcion
            // 
            ColDescripcion.HeaderText = "Descripción";
            ColDescripcion.MinimumWidth = 6;
            ColDescripcion.Name = "ColDescripcion";
            ColDescripcion.Width = 240;
            // 
            // colSector
            // 
            colSector.HeaderText = "Sector";
            colSector.MinimumWidth = 6;
            colSector.Name = "colSector";
            colSector.Width = 125;
            // 
            // colPrioridad
            // 
            colPrioridad.HeaderText = "Prioridad";
            colPrioridad.MinimumWidth = 6;
            colPrioridad.Name = "colPrioridad";
            colPrioridad.Width = 125;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.MinimumWidth = 6;
            colEstado.Name = "colEstado";
            colEstado.Width = 125;
            // 
            // lbl_Casos
            // 
            lbl_Casos.AutoSize = true;
            lbl_Casos.Location = new Point(21, 22);
            lbl_Casos.Name = "lbl_Casos";
            lbl_Casos.Size = new Size(103, 20);
            lbl_Casos.TabIndex = 11;
            lbl_Casos.Text = "Falla a reparar";
            lbl_Casos.Click += label1_Click;
            // 
            // FormAsignacionTecnico
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(797, 403);
            Controls.Add(lbl_Casos);
            Controls.Add(btnCancelar);
            Controls.Add(btnAsignar);
            Controls.Add(cboTecnico);
            Controls.Add(lblTecnico);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAsignacionTecnico";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Asignar técnico";
            Load += FormAsignacionTecnico_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label lblTecnico;
        private ComboBox cboTecnico;
        private Button btnAsignar;
        private Button btnCancelar;
        private DataGridViewTextBoxColumn ColID;
        private DataGridViewTextBoxColumn ColDescripcion;
        private DataGridViewTextBoxColumn colSector;
        private DataGridViewTextBoxColumn colPrioridad;
        private DataGridViewTextBoxColumn colEstado;
        private Label lbl_Casos;
    }
}