namespace WinForms_Actividad___Kiara_Rey_Grange
{
    partial class FormReporteFalla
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
            lblEmpleado = new Label();
            lblSector = new Label();
            lblDescripcion = new Label();
            lblPrioridad = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            comboBox1 = new ComboBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.Location = new Point(27, 42);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(77, 20);
            lblEmpleado.TabIndex = 0;
            lblEmpleado.Text = "Empleado";
            lblEmpleado.Click += label1_Click;
            // 
            // lblSector
            // 
            lblSector.AutoSize = true;
            lblSector.Location = new Point(27, 112);
            lblSector.Name = "lblSector";
            lblSector.Size = new Size(123, 20);
            lblSector.TabIndex = 1;
            lblSector.Text = "Sector/Ubicación";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(27, 180);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(157, 20);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "Descripción de la falla";
            // 
            // lblPrioridad
            // 
            lblPrioridad.AutoSize = true;
            lblPrioridad.Location = new Point(27, 251);
            lblPrioridad.Name = "lblPrioridad";
            lblPrioridad.Size = new Size(70, 20);
            lblPrioridad.TabIndex = 3;
            lblPrioridad.Text = "Prioridad";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(27, 65);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(522, 27);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(27, 135);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(522, 27);
            textBox2.TabIndex = 5;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(27, 203);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(522, 27);
            textBox3.TabIndex = 6;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Baja", "Media ", "Alta" });
            comboBox1.Location = new Point(27, 274);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(522, 28);
            comboBox1.TabIndex = 7;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(355, 348);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(94, 29);
            btnAceptar.TabIndex = 8;
            btnAceptar.Text = "Reportar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += button1_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(455, 348);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FormReporteFalla
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 403);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(comboBox1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lblPrioridad);
            Controls.Add(lblDescripcion);
            Controls.Add(lblSector);
            Controls.Add(lblEmpleado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReporteFalla";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reporte de Falla";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmpleado;
        private Label lblSector;
        private Label lblDescripcion;
        private Label lblPrioridad;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private ComboBox comboBox1;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}
