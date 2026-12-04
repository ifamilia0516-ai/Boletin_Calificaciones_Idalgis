namespace BoletinCalificaciones
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblTituloNombre;
        private System.Windows.Forms.TextBox txtEstudiante;
        private System.Windows.Forms.Label lblTituloTanda;
        private System.Windows.Forms.RadioButton rdbMatutina;
        private System.Windows.Forms.RadioButton rdbVespertina;

        private System.Windows.Forms.GroupBox grpRegistro;
        private System.Windows.Forms.Label lblTituloAsignatura;
        private System.Windows.Forms.ComboBox cmbAsignatura;
        private System.Windows.Forms.Label lblTituloPeriodos;
        private System.Windows.Forms.Label lblP1;
        private System.Windows.Forms.Label lblP2;
        private System.Windows.Forms.Label lblP3;
        private System.Windows.Forms.Label lblP4;
        private System.Windows.Forms.TextBox txtP1;
        private System.Windows.Forms.TextBox txtP2;
        private System.Windows.Forms.TextBox txtP3;
        private System.Windows.Forms.TextBox txtP4;
        private System.Windows.Forms.CheckBox chkAsistencia;
        private System.Windows.Forms.Button btnRegistrar;

        private System.Windows.Forms.GroupBox grpBoletin;
        private System.Windows.Forms.ListBox lstBoletin;

        private System.Windows.Forms.GroupBox grpResumen;
        private System.Windows.Forms.Label lblTxtPromedio;
        private System.Windows.Forms.Label lblTxtAprobadas;
        private System.Windows.Forms.Label lblTxtRecuperacion;
        private System.Windows.Forms.Label lblTxtReprobadas;
        private System.Windows.Forms.Label lblTxtSituacion;
        private System.Windows.Forms.Label lblPromedioGeneral;
        private System.Windows.Forms.Label lblAprobadas;
        private System.Windows.Forms.Label lblRecuperacion;
        private System.Windows.Forms.Label lblReprobadas;
        private System.Windows.Forms.Label lblSituacion;

        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            grpDatos = new GroupBox();
            lblTituloNombre = new Label();
            txtEstudiante = new TextBox();
            lblTituloTanda = new Label();
            rdbMatutina = new RadioButton();
            rdbVespertina = new RadioButton();
            grpRegistro = new GroupBox();
            lblTituloAsignatura = new Label();
            cmbAsignatura = new ComboBox();
            lblTituloPeriodos = new Label();
            lblP1 = new Label();
            lblP2 = new Label();
            lblP3 = new Label();
            lblP4 = new Label();
            txtP1 = new TextBox();
            txtP2 = new TextBox();
            txtP3 = new TextBox();
            txtP4 = new TextBox();
            chkAsistencia = new CheckBox();
            btnRegistrar = new Button();
            grpBoletin = new GroupBox();
            lstBoletin = new ListBox();
            grpResumen = new GroupBox();
            lblTxtPromedio = new Label();
            lblTxtAprobadas = new Label();
            lblTxtRecuperacion = new Label();
            lblTxtReprobadas = new Label();
            lblTxtSituacion = new Label();
            lblPromedioGeneral = new Label();
            lblAprobadas = new Label();
            lblRecuperacion = new Label();
            lblReprobadas = new Label();
            lblSituacion = new Label();
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            grpDatos.SuspendLayout();
            grpRegistro.SuspendLayout();
            grpBoletin.SuspendLayout();
            grpResumen.SuspendLayout();
            SuspendLayout();
            // 
            // grpDatos
            // 
            grpDatos.BackColor = Color.FromArgb(255, 255, 192);
            grpDatos.Controls.Add(lblTituloNombre);
            grpDatos.Controls.Add(txtEstudiante);
            grpDatos.Controls.Add(lblTituloTanda);
            grpDatos.Controls.Add(rdbMatutina);
            grpDatos.Controls.Add(rdbVespertina);
            grpDatos.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpDatos.Location = new Point(20, 17);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(440, 140);
            grpDatos.TabIndex = 0;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del estudiante";
            // 
            // lblTituloNombre
            // 
            lblTituloNombre.AutoSize = true;
            lblTituloNombre.Font = new Font("Stencil", 9.75F);
            lblTituloNombre.Location = new Point(18, 35);
            lblTituloNombre.Name = "lblTituloNombre";
            lblTituloNombre.Size = new Size(64, 16);
            lblTituloNombre.TabIndex = 0;
            lblTituloNombre.Text = "Nombre:";
            // 
            // txtEstudiante
            // 
            txtEstudiante.BackColor = SystemColors.ActiveCaption;
            txtEstudiante.Font = new Font("Stencil", 9.75F);
            txtEstudiante.Location = new Point(95, 32);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.PlaceholderText = "Ej.: María Pérez";
            txtEstudiante.Size = new Size(320, 23);
            txtEstudiante.TabIndex = 1;
            // 
            // lblTituloTanda
            // 
            lblTituloTanda.AutoSize = true;
            lblTituloTanda.Font = new Font("Stencil", 9.75F);
            lblTituloTanda.Location = new Point(18, 80);
            lblTituloTanda.Name = "lblTituloTanda";
            lblTituloTanda.Size = new Size(52, 16);
            lblTituloTanda.TabIndex = 2;
            lblTituloTanda.Text = "Tanda:";
            // 
            // rdbMatutina
            // 
            rdbMatutina.AutoSize = true;
            rdbMatutina.Font = new Font("Stencil", 9.75F);
            rdbMatutina.Location = new Point(95, 79);
            rdbMatutina.Name = "rdbMatutina";
            rdbMatutina.Size = new Size(90, 20);
            rdbMatutina.TabIndex = 2;
            rdbMatutina.Text = "Matutina";
            rdbMatutina.UseVisualStyleBackColor = true;
            // 
            // rdbVespertina
            // 
            rdbVespertina.AutoSize = true;
            rdbVespertina.Font = new Font("Stencil", 9.75F);
            rdbVespertina.Location = new Point(205, 79);
            rdbVespertina.Name = "rdbVespertina";
            rdbVespertina.Size = new Size(103, 20);
            rdbVespertina.TabIndex = 3;
            rdbVespertina.Text = "Vespertina";
            rdbVespertina.UseVisualStyleBackColor = true;
            // 
            // grpRegistro
            // 
            grpRegistro.BackColor = Color.FromArgb(255, 255, 192);
            grpRegistro.Controls.Add(lblTituloAsignatura);
            grpRegistro.Controls.Add(cmbAsignatura);
            grpRegistro.Controls.Add(lblTituloPeriodos);
            grpRegistro.Controls.Add(lblP1);
            grpRegistro.Controls.Add(lblP2);
            grpRegistro.Controls.Add(lblP3);
            grpRegistro.Controls.Add(lblP4);
            grpRegistro.Controls.Add(txtP1);
            grpRegistro.Controls.Add(txtP2);
            grpRegistro.Controls.Add(txtP3);
            grpRegistro.Controls.Add(txtP4);
            grpRegistro.Controls.Add(chkAsistencia);
            grpRegistro.Controls.Add(btnRegistrar);
            grpRegistro.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpRegistro.Location = new Point(20, 172);
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Size = new Size(422, 245);
            grpRegistro.TabIndex = 1;
            grpRegistro.TabStop = false;
            grpRegistro.Text = "Registro de asignatura";
            // 
            // lblTituloAsignatura
            // 
            lblTituloAsignatura.AutoSize = true;
            lblTituloAsignatura.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloAsignatura.Location = new Point(18, 35);
            lblTituloAsignatura.Name = "lblTituloAsignatura";
            lblTituloAsignatura.Size = new Size(90, 16);
            lblTituloAsignatura.TabIndex = 0;
            lblTituloAsignatura.Text = "Asignatura:";
            // 
            // cmbAsignatura
            // 
            cmbAsignatura.BackColor = SystemColors.ActiveCaption;
            cmbAsignatura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsignatura.Font = new Font("Segoe UI", 9.5F);
            cmbAsignatura.FormattingEnabled = true;
            cmbAsignatura.Location = new Point(105, 32);
            cmbAsignatura.Name = "cmbAsignatura";
            cmbAsignatura.Size = new Size(310, 25);
            cmbAsignatura.TabIndex = 0;
            // 
            // lblTituloPeriodos
            // 
            lblTituloPeriodos.AutoSize = true;
            lblTituloPeriodos.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloPeriodos.Location = new Point(18, 71);
            lblTituloPeriodos.Name = "lblTituloPeriodos";
            lblTituloPeriodos.Size = new Size(252, 16);
            lblTituloPeriodos.TabIndex = 1;
            lblTituloPeriodos.Text = "Calificaciones por período (0 a 100):";
            // 
            // lblP1
            // 
            lblP1.AutoSize = true;
            lblP1.Font = new Font("Stencil", 9F);
            lblP1.Location = new Point(32, 95);
            lblP1.Name = "lblP1";
            lblP1.Size = new Size(22, 14);
            lblP1.TabIndex = 2;
            lblP1.Text = "P1";
            // 
            // lblP2
            // 
            lblP2.AutoSize = true;
            lblP2.Font = new Font("Stencil", 9F);
            lblP2.Location = new Point(122, 95);
            lblP2.Name = "lblP2";
            lblP2.Size = new Size(22, 14);
            lblP2.TabIndex = 3;
            lblP2.Text = "P2";
            // 
            // lblP3
            // 
            lblP3.AutoSize = true;
            lblP3.Font = new Font("Stencil", 9F);
            lblP3.Location = new Point(212, 95);
            lblP3.Name = "lblP3";
            lblP3.Size = new Size(22, 14);
            lblP3.TabIndex = 4;
            lblP3.Text = "P3";
            // 
            // lblP4
            // 
            lblP4.AutoSize = true;
            lblP4.Font = new Font("Stencil", 9F);
            lblP4.Location = new Point(302, 95);
            lblP4.Name = "lblP4";
            lblP4.Size = new Size(22, 14);
            lblP4.TabIndex = 5;
            lblP4.Text = "P4";
            // 
            // txtP1
            // 
            txtP1.BackColor = SystemColors.ActiveCaption;
            txtP1.Font = new Font("Segoe UI", 9.5F);
            txtP1.Location = new Point(20, 114);
            txtP1.Name = "txtP1";
            txtP1.Size = new Size(75, 24);
            txtP1.TabIndex = 1;
            // 
            // txtP2
            // 
            txtP2.BackColor = SystemColors.ActiveCaption;
            txtP2.Font = new Font("Segoe UI", 9.5F);
            txtP2.Location = new Point(110, 114);
            txtP2.Name = "txtP2";
            txtP2.Size = new Size(75, 24);
            txtP2.TabIndex = 2;
            // 
            // txtP3
            // 
            txtP3.BackColor = SystemColors.ActiveCaption;
            txtP3.Font = new Font("Segoe UI", 9.5F);
            txtP3.Location = new Point(200, 114);
            txtP3.Name = "txtP3";
            txtP3.Size = new Size(75, 24);
            txtP3.TabIndex = 3;
            // 
            // txtP4
            // 
            txtP4.BackColor = SystemColors.ActiveCaption;
            txtP4.Font = new Font("Segoe UI", 9.5F);
            txtP4.Location = new Point(290, 114);
            txtP4.Name = "txtP4";
            txtP4.Size = new Size(75, 24);
            txtP4.TabIndex = 4;
            // 
            // chkAsistencia
            // 
            chkAsistencia.AutoSize = true;
            chkAsistencia.Checked = true;
            chkAsistencia.CheckState = CheckState.Checked;
            chkAsistencia.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkAsistencia.Location = new Point(20, 155);
            chkAsistencia.Name = "chkAsistencia";
            chkAsistencia.Size = new Size(259, 20);
            chkAsistencia.TabIndex = 5;
            chkAsistencia.Text = "Cumple la asistencia mínima (80 %)";
            chkAsistencia.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.ActiveCaption;
            btnRegistrar.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.Black;
            btnRegistrar.Location = new Point(20, 192);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(395, 39);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar asignatura";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // grpBoletin
            // 
            grpBoletin.BackColor = Color.FromArgb(255, 255, 192);
            grpBoletin.Controls.Add(lstBoletin);
            grpBoletin.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpBoletin.Location = new Point(498, 17);
            grpBoletin.Name = "grpBoletin";
            grpBoletin.Size = new Size(420, 196);
            grpBoletin.TabIndex = 2;
            grpBoletin.TabStop = false;
            grpBoletin.Text = "Boletín del estudiante";
            // 
            // lstBoletin
            // 
            lstBoletin.BackColor = Color.FromArgb(255, 255, 192);
            lstBoletin.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstBoletin.FormattingEnabled = true;
            lstBoletin.Location = new Point(16, 30);
            lstBoletin.Name = "lstBoletin";
            lstBoletin.Size = new Size(388, 132);
            lstBoletin.TabIndex = 0;
            // 
            // grpResumen
            // 
            grpResumen.BackColor = Color.FromArgb(255, 255, 192);
            grpResumen.Controls.Add(lblTxtPromedio);
            grpResumen.Controls.Add(lblTxtAprobadas);
            grpResumen.Controls.Add(lblTxtRecuperacion);
            grpResumen.Controls.Add(lblTxtReprobadas);
            grpResumen.Controls.Add(lblTxtSituacion);
            grpResumen.Controls.Add(lblPromedioGeneral);
            grpResumen.Controls.Add(lblAprobadas);
            grpResumen.Controls.Add(lblRecuperacion);
            grpResumen.Controls.Add(lblReprobadas);
            grpResumen.Controls.Add(lblSituacion);
            grpResumen.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpResumen.Location = new Point(22, 422);
            grpResumen.Name = "grpResumen";
            grpResumen.Size = new Size(420, 213);
            grpResumen.TabIndex = 3;
            grpResumen.TabStop = false;
            grpResumen.Text = "Resumen";
            // 
            // lblTxtPromedio
            // 
            lblTxtPromedio.AutoSize = true;
            lblTxtPromedio.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTxtPromedio.ForeColor = SystemColors.ControlText;
            lblTxtPromedio.Location = new Point(18, 34);
            lblTxtPromedio.Name = "lblTxtPromedio";
            lblTxtPromedio.Size = new Size(135, 16);
            lblTxtPromedio.TabIndex = 0;
            lblTxtPromedio.Text = "Promedio general:";
            // 
            // lblTxtAprobadas
            // 
            lblTxtAprobadas.AutoSize = true;
            lblTxtAprobadas.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTxtAprobadas.ForeColor = SystemColors.ControlText;
            lblTxtAprobadas.Location = new Point(18, 62);
            lblTxtAprobadas.Name = "lblTxtAprobadas";
            lblTxtAprobadas.Size = new Size(84, 16);
            lblTxtAprobadas.TabIndex = 1;
            lblTxtAprobadas.Text = "Aprobadas:";
            // 
            // lblTxtRecuperacion
            // 
            lblTxtRecuperacion.AutoSize = true;
            lblTxtRecuperacion.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTxtRecuperacion.ForeColor = SystemColors.ControlText;
            lblTxtRecuperacion.Location = new Point(18, 90);
            lblTxtRecuperacion.Name = "lblTxtRecuperacion";
            lblTxtRecuperacion.Size = new Size(128, 16);
            lblTxtRecuperacion.TabIndex = 2;
            lblTxtRecuperacion.Text = "En recuperación:";
            // 
            // lblTxtReprobadas
            // 
            lblTxtReprobadas.AutoSize = true;
            lblTxtReprobadas.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTxtReprobadas.ForeColor = SystemColors.ControlText;
            lblTxtReprobadas.Location = new Point(18, 118);
            lblTxtReprobadas.Name = "lblTxtReprobadas";
            lblTxtReprobadas.Size = new Size(93, 16);
            lblTxtReprobadas.TabIndex = 3;
            lblTxtReprobadas.Text = "Reprobadas:";
            // 
            // lblTxtSituacion
            // 
            lblTxtSituacion.AutoSize = true;
            lblTxtSituacion.Font = new Font("Stencil", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTxtSituacion.ForeColor = SystemColors.ControlText;
            lblTxtSituacion.Location = new Point(18, 151);
            lblTxtSituacion.Name = "lblTxtSituacion";
            lblTxtSituacion.Size = new Size(78, 16);
            lblTxtSituacion.TabIndex = 4;
            lblTxtSituacion.Text = "Situación:";
            // 
            // lblPromedioGeneral
            // 
            lblPromedioGeneral.AutoSize = true;
            lblPromedioGeneral.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPromedioGeneral.ForeColor = SystemColors.ControlText;
            lblPromedioGeneral.Location = new Point(345, 34);
            lblPromedioGeneral.Name = "lblPromedioGeneral";
            lblPromedioGeneral.Size = new Size(33, 17);
            lblPromedioGeneral.TabIndex = 5;
            lblPromedioGeneral.Text = "0.00";
            // 
            // lblAprobadas
            // 
            lblAprobadas.AutoSize = true;
            lblAprobadas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAprobadas.ForeColor = SystemColors.ControlText;
            lblAprobadas.Location = new Point(365, 62);
            lblAprobadas.Name = "lblAprobadas";
            lblAprobadas.Size = new Size(15, 17);
            lblAprobadas.TabIndex = 6;
            lblAprobadas.Text = "0";
            // 
            // lblRecuperacion
            // 
            lblRecuperacion.AutoSize = true;
            lblRecuperacion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRecuperacion.ForeColor = SystemColors.ControlText;
            lblRecuperacion.Location = new Point(365, 90);
            lblRecuperacion.Name = "lblRecuperacion";
            lblRecuperacion.Size = new Size(15, 17);
            lblRecuperacion.TabIndex = 7;
            lblRecuperacion.Text = "0";
            // 
            // lblReprobadas
            // 
            lblReprobadas.AutoSize = true;
            lblReprobadas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblReprobadas.ForeColor = SystemColors.ControlText;
            lblReprobadas.Location = new Point(365, 118);
            lblReprobadas.Name = "lblReprobadas";
            lblReprobadas.Size = new Size(15, 17);
            lblReprobadas.TabIndex = 8;
            lblReprobadas.Text = "0";
            // 
            // lblSituacion
            // 
            lblSituacion.AutoSize = true;
            lblSituacion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSituacion.ForeColor = SystemColors.ControlText;
            lblSituacion.Location = new Point(88, 151);
            lblSituacion.Name = "lblSituacion";
            lblSituacion.Size = new Size(13, 17);
            lblSituacion.TabIndex = 9;
            lblSituacion.Text = "-";
            // 
            // btnResumen
            // 
            btnResumen.BackColor = Color.FromArgb(255, 255, 192);
            btnResumen.Font = new Font("Stencil", 9.75F);
            btnResumen.Location = new Point(498, 365);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(296, 36);
            btnResumen.TabIndex = 4;
            btnResumen.Text = "Mostrar resumen";
            btnResumen.UseVisualStyleBackColor = false;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(255, 255, 192);
            btnLimpiar.Font = new Font("Stencil", 9.75F);
            btnLimpiar.Location = new Point(498, 305);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(296, 37);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(255, 255, 192);
            btnSalir.Font = new Font("Stencil", 9.75F);
            btnSalir.Location = new Point(498, 248);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(296, 37);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(934, 641);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnResumen);
            Controls.Add(grpResumen);
            Controls.Add(grpBoletin);
            Controls.Add(grpRegistro);
            Controls.Add(grpDatos);
            Font = new Font("Forte", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Boletín de Calificaciones";
            Load += Form1_Load;
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            grpRegistro.ResumeLayout(false);
            grpRegistro.PerformLayout();
            grpBoletin.ResumeLayout(false);
            grpResumen.ResumeLayout(false);
            grpResumen.PerformLayout();
            ResumeLayout(false);
        }
    }
}
