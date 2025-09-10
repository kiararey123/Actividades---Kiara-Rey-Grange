namespace WinForms_Actividad___Kiara_Rey_Grange
{
    partial class FormRegistrarReparacion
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
            lstIncidentesAsignados = new ListBox();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            txtTrabajosRealizados = new TextBox();
            btnGuardar = new Button();
            btnVolver = new Button();
            lblAsignados = new Label();
            lblTrabajos = new Label();
            dtpFin = new Label();
            SuspendLayout();
            // 
            // lstIncidentesAsignados
            // 
            lstIncidentesAsignados.FormattingEnabled = true;
            lstIncidentesAsignados.Location = new Point(29, 88);
            lstIncidentesAsignados.Name = "lstIncidentesAsignados";
            lstIncidentesAsignados.Size = new Size(349, 24);
            lstIncidentesAsignados.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(-5, 185);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(29, 244);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(349, 27);
            dateTimePicker1.TabIndex = 2;
            // 
            // txtTrabajosRealizados
            // 
            txtTrabajosRealizados.Location = new Point(29, 170);
            txtTrabajosRealizados.Name = "txtTrabajosRealizados";
            txtTrabajosRealizados.Size = new Size(349, 27);
            txtTrabajosRealizados.TabIndex = 4;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(174, 350);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(284, 350);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 12;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // lblAsignados
            // 
            lblAsignados.AutoSize = true;
            lblAsignados.Location = new Point(29, 65);
            lblAsignados.Name = "lblAsignados";
            lblAsignados.Size = new Size(139, 20);
            lblAsignados.TabIndex = 13;
            lblAsignados.Text = "Incidente trabajado";
            lblAsignados.Click += lblAsignados_Click_1;
            // 
            // lblTrabajos
            // 
            lblTrabajos.AutoSize = true;
            lblTrabajos.Location = new Point(29, 147);
            lblTrabajos.Name = "lblTrabajos";
            lblTrabajos.Size = new Size(125, 20);
            lblTrabajos.TabIndex = 14;
            lblTrabajos.Text = "Trabajo realizado";
            // 
            // dtpFin
            // 
            dtpFin.AutoSize = true;
            dtpFin.Location = new Point(29, 221);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(184, 20);
            dtpFin.TabIndex = 15;
            dtpFin.Text = "Fecha/hora de finalización";
            // 
            // FormRegistrarReparacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(403, 403);
            Controls.Add(dtpFin);
            Controls.Add(lblTrabajos);
            Controls.Add(lblAsignados);
            Controls.Add(btnVolver);
            Controls.Add(btnGuardar);
            Controls.Add(txtTrabajosRealizados);
            Controls.Add(dateTimePicker1);
            Controls.Add(label1);
            Controls.Add(lstIncidentesAsignados);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRegistrarReparacion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrar reparación";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstIncidentesAsignados;
        private Label label1;
        private DateTimePicker dateTimePicker1;
        private TextBox txtTrabajosRealizados;
        private Button btnGuardar;
        private Button btnVolver;
        private Label lblAsignados;
        private Label lblTrabajos;
        private Label dtpFin;
    }
}
