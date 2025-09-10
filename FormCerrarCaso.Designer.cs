namespace WinForms_Actividad___Kiara_Rey_Grange
{
    partial class FormCerrarCaso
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
            dgvARevisar = new DataGridView();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            btnCerrarCaso = new Button();
            btnVolver = new Button();
            colID = new DataGridViewTextBoxColumn();
            colDescripcion = new DataGridViewTextBoxColumn();
            colSector = new DataGridViewTextBoxColumn();
            colPrioridad = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            colTecnico = new DataGridViewTextBoxColumn();
            colFechaTrabajo = new DataGridViewTextBoxColumn();
            lbl_CasosCerrar = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvARevisar).BeginInit();
            SuspendLayout();
            // 
            // dgvARevisar
            // 
            dgvARevisar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvARevisar.Columns.AddRange(new DataGridViewColumn[] { colID, colDescripcion, colSector, colPrioridad, colEstado, colTecnico, colFechaTrabajo });
            dgvARevisar.Location = new Point(28, 49);
            dgvARevisar.Name = "dgvARevisar";
            dgvARevisar.RowHeadersWidth = 51;
            dgvARevisar.Size = new Size(1034, 213);
            dgvARevisar.TabIndex = 0;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(28, 284);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(105, 20);
            lblObservaciones.TabIndex = 1;
            lblObservaciones.Text = "Observaciones";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(28, 307);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(695, 27);
            txtObservaciones.TabIndex = 2;
            txtObservaciones.TextChanged += txtObservaciones_TextChanged;
            // 
            // btnCerrarCaso
            // 
            btnCerrarCaso.Location = new Point(874, 358);
            btnCerrarCaso.Name = "btnCerrarCaso";
            btnCerrarCaso.Size = new Size(88, 29);
            btnCerrarCaso.TabIndex = 10;
            btnCerrarCaso.Text = "Cerrar caso";
            btnCerrarCaso.UseVisualStyleBackColor = true;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(974, 358);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(88, 29);
            btnVolver.TabIndex = 11;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // colID
            // 
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.Width = 80;
            // 
            // colDescripcion
            // 
            colDescripcion.HeaderText = "Descripción";
            colDescripcion.MinimumWidth = 6;
            colDescripcion.Name = "colDescripcion";
            colDescripcion.Width = 200;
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
            // colTecnico
            // 
            colTecnico.HeaderText = "Técnico asignado";
            colTecnico.MinimumWidth = 6;
            colTecnico.Name = "colTecnico";
            colTecnico.Width = 200;
            // 
            // colFechaTrabajo
            // 
            colFechaTrabajo.HeaderText = "Fecha intervención";
            colFechaTrabajo.MinimumWidth = 6;
            colFechaTrabajo.Name = "colFechaTrabajo";
            colFechaTrabajo.Width = 125;
            // 
            // lbl_CasosCerrar
            // 
            lbl_CasosCerrar.AutoSize = true;
            lbl_CasosCerrar.Location = new Point(28, 26);
            lbl_CasosCerrar.Name = "lbl_CasosCerrar";
            lbl_CasosCerrar.Size = new Size(95, 20);
            lbl_CasosCerrar.TabIndex = 12;
            lbl_CasosCerrar.Text = "Caso a cerrar";
            lbl_CasosCerrar.Click += label1_Click;
            // 
            // FormCerrarCaso
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1092, 403);
            Controls.Add(lbl_CasosCerrar);
            Controls.Add(btnVolver);
            Controls.Add(btnCerrarCaso);
            Controls.Add(txtObservaciones);
            Controls.Add(lblObservaciones);
            Controls.Add(dgvARevisar);
            Name = "FormCerrarCaso";
            Text = "Revisión y cierre";
            Load += FormCerrarCaso_Load;
            ((System.ComponentModel.ISupportInitialize)dgvARevisar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvARevisar;
        private Label lblObservaciones;
        private TextBox txtObservaciones;
        private Button btnCerrarCaso;
        private Button btnVolver;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colDescripcion;
        private DataGridViewTextBoxColumn colSector;
        private DataGridViewTextBoxColumn colPrioridad;
        private DataGridViewTextBoxColumn colEstado;
        private DataGridViewTextBoxColumn colTecnico;
        private DataGridViewTextBoxColumn colFechaTrabajo;
        private Label lbl_CasosCerrar;
    }
}