namespace SistemaEmpleados
{
    partial class Form1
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
            lblTitulo = new Label();
            grpDatos = new GroupBox();
            btnGuardar = new Button();
            txtIngreso = new TextBox();
            label5 = new Label();
            txtNacimiento = new TextBox();
            label4 = new Label();
            txtGenero = new TextBox();
            label3 = new Label();
            txtApellido = new TextBox();
            label2 = new Label();
            txtNombre = new TextBox();
            label1 = new Label();
            grpFoto = new GroupBox();
            picFoto = new PictureBox();
            lblGeneroFoto = new Label();
            grpSalario = new GroupBox();
            txtSalario = new TextBox();
            btnModificar = new Button();
            label6 = new Label();
            grpCalculos = new GroupBox();
            btnPrestaciones = new Button();
            txtPrestaciones = new TextBox();
            btnAntiguedad = new Button();
            txtAntiguedad = new TextBox();
            btnEdad = new Button();
            txtEdad = new TextBox();
            btnMesesTrabajados = new Button();
            grpDatos.SuspendLayout();
            grpFoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            grpSalario.SuspendLayout();
            grpCalculos.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.RightToLeft = RightToLeft.No;
            lblTitulo.Size = new Size(640, 50);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Sistema Manejador de Empleados";
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(btnGuardar);
            grpDatos.Controls.Add(txtIngreso);
            grpDatos.Controls.Add(label5);
            grpDatos.Controls.Add(txtNacimiento);
            grpDatos.Controls.Add(label4);
            grpDatos.Controls.Add(txtGenero);
            grpDatos.Controls.Add(label3);
            grpDatos.Controls.Add(txtApellido);
            grpDatos.Controls.Add(label2);
            grpDatos.Controls.Add(txtNombre);
            grpDatos.Controls.Add(label1);
            grpDatos.Location = new Point(15, 60);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(440, 240);
            grpDatos.TabIndex = 1;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos Generales";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(15, 200);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(405, 32);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar datos";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtIngreso
            // 
            txtIngreso.Location = new Point(190, 165);
            txtIngreso.Name = "txtIngreso";
            txtIngreso.Size = new Size(230, 23);
            txtIngreso.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 168);
            label5.Name = "label5";
            label5.Size = new Size(99, 15);
            label5.TabIndex = 8;
            label5.Text = "Fecha de ingreso:";
            // 
            // txtNacimiento
            // 
            txtNacimiento.Location = new Point(190, 131);
            txtNacimiento.Name = "txtNacimiento";
            txtNacimiento.Size = new Size(230, 23);
            txtNacimiento.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 131);
            label4.Name = "label4";
            label4.Size = new Size(120, 15);
            label4.TabIndex = 6;
            label4.Text = "Fecha de nacimiento:";
            // 
            // txtGenero
            // 
            txtGenero.Location = new Point(190, 97);
            txtGenero.Name = "txtGenero";
            txtGenero.Size = new Size(230, 23);
            txtGenero.TabIndex = 5;
            txtGenero.TextChanged += txtGenero_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 100);
            label3.Name = "label3";
            label3.Size = new Size(85, 15);
            label3.TabIndex = 4;
            label3.Text = "Género (m / f):";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(190, 63);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(230, 23);
            txtApellido.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 66);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 2;
            label2.Text = "Apellido:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(190, 29);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(230, 23);
            txtNombre.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 32);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // grpFoto
            // 
            grpFoto.Controls.Add(picFoto);
            grpFoto.Controls.Add(lblGeneroFoto);
            grpFoto.Location = new Point(465, 60);
            grpFoto.Name = "grpFoto";
            grpFoto.Size = new Size(160, 240);
            grpFoto.TabIndex = 2;
            grpFoto.TabStop = false;
            grpFoto.Text = "Fotografía";
            // 
            // picFoto
            // 
            picFoto.Location = new Point(10, 28);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(140, 160);
            picFoto.TabIndex = 0;
            picFoto.TabStop = false;
            // 
            // lblGeneroFoto
            // 
            lblGeneroFoto.AutoSize = true;
            lblGeneroFoto.Location = new Point(6, 200);
            lblGeneroFoto.Name = "lblGeneroFoto";
            lblGeneroFoto.Size = new Size(38, 15);
            lblGeneroFoto.TabIndex = 3;
            lblGeneroFoto.Text = "label6";
            // 
            // grpSalario
            // 
            grpSalario.Controls.Add(txtSalario);
            grpSalario.Controls.Add(btnModificar);
            grpSalario.Controls.Add(label6);
            grpSalario.Location = new Point(15, 310);
            grpSalario.Name = "grpSalario";
            grpSalario.Size = new Size(610, 70);
            grpSalario.TabIndex = 4;
            grpSalario.TabStop = false;
            grpSalario.Text = "Salario";
            // 
            // txtSalario
            // 
            txtSalario.Location = new Point(120, 28);
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(310, 23);
            txtSalario.TabIndex = 6;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(450, 22);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(150, 34);
            btnModificar.TabIndex = 5;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 36);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 5;
            label6.Text = "Salario ($):";
            // 
            // grpCalculos
            // 
            grpCalculos.Controls.Add(btnPrestaciones);
            grpCalculos.Controls.Add(txtPrestaciones);
            grpCalculos.Controls.Add(btnAntiguedad);
            grpCalculos.Controls.Add(txtAntiguedad);
            grpCalculos.Controls.Add(btnEdad);
            grpCalculos.Controls.Add(txtEdad);
            grpCalculos.Location = new Point(15, 390);
            grpCalculos.Name = "grpCalculos";
            grpCalculos.Size = new Size(610, 145);
            grpCalculos.TabIndex = 6;
            grpCalculos.TabStop = false;
            grpCalculos.Text = "Cálculos";
            // 
            // btnPrestaciones
            // 
            btnPrestaciones.Location = new Point(380, 102);
            btnPrestaciones.Name = "btnPrestaciones";
            btnPrestaciones.Size = new Size(215, 34);
            btnPrestaciones.TabIndex = 5;
            btnPrestaciones.Text = "Calcular Prestaciones\t";
            btnPrestaciones.UseVisualStyleBackColor = true;
            btnPrestaciones.Click += btnPrestaciones_Click;
            // 
            // txtPrestaciones
            // 
            txtPrestaciones.Location = new Point(15, 105);
            txtPrestaciones.Name = "txtPrestaciones";
            txtPrestaciones.Size = new Size(350, 23);
            txtPrestaciones.TabIndex = 4;
            // 
            // btnAntiguedad
            // 
            btnAntiguedad.Location = new Point(380, 62);
            btnAntiguedad.Name = "btnAntiguedad";
            btnAntiguedad.Size = new Size(215, 34);
            btnAntiguedad.TabIndex = 3;
            btnAntiguedad.Text = "Calcular Antigüedad";
            btnAntiguedad.UseVisualStyleBackColor = true;
            btnAntiguedad.Click += btnAntiguedad_Click;
            // 
            // txtAntiguedad
            // 
            txtAntiguedad.Location = new Point(15, 65);
            txtAntiguedad.Name = "txtAntiguedad";
            txtAntiguedad.Size = new Size(350, 23);
            txtAntiguedad.TabIndex = 2;
            // 
            // btnEdad
            // 
            btnEdad.Location = new Point(380, 22);
            btnEdad.Name = "btnEdad";
            btnEdad.Size = new Size(215, 34);
            btnEdad.TabIndex = 1;
            btnEdad.Text = "Calcular Edad";
            btnEdad.UseVisualStyleBackColor = true;
            btnEdad.Click += btnEdad_Click;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(15, 25);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(350, 23);
            txtEdad.TabIndex = 0;
            // 
            // btnMesesTrabajados
            // 
            btnMesesTrabajados.BackColor = Color.DarkCyan;
            btnMesesTrabajados.FlatStyle = FlatStyle.Flat;
            btnMesesTrabajados.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMesesTrabajados.ForeColor = SystemColors.ControlLightLight;
            btnMesesTrabajados.Location = new Point(120, 541);
            btnMesesTrabajados.Name = "btnMesesTrabajados";
            btnMesesTrabajados.Size = new Size(155, 36);
            btnMesesTrabajados.TabIndex = 7;
            btnMesesTrabajados.Text = "opcion 1";
            btnMesesTrabajados.UseVisualStyleBackColor = false;
            btnMesesTrabajados.Click += btnMesesTrabajados_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 583);
            Controls.Add(btnMesesTrabajados);
            Controls.Add(grpCalculos);
            Controls.Add(grpSalario);
            Controls.Add(grpFoto);
            Controls.Add(grpDatos);
            Controls.Add(lblTitulo);
            Name = "Form1";
            Text = "Form1";
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            grpFoto.ResumeLayout(false);
            grpFoto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            grpSalario.ResumeLayout(false);
            grpSalario.PerformLayout();
            grpCalculos.ResumeLayout(false);
            grpCalculos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private GroupBox grpDatos;
        private TextBox txtNombre;
        private Label label1;
        private Label label2;
        private TextBox txtApellido;
        private TextBox txtIngreso;
        private Label label5;
        private TextBox txtNacimiento;
        private Label label4;
        private TextBox txtGenero;
        private Label label3;
        private Button btnGuardar;
        private GroupBox grpFoto;
        private PictureBox picFoto;
        private Label lblGeneroFoto;
        private GroupBox grpSalario;
        private Label label6;
        private TextBox txtSalario;
        private Button btnModificar;
        private GroupBox grpCalculos;
        private TextBox txtEdad;
        private TextBox txtPrestaciones;
        private Button btnAntiguedad;
        private TextBox txtAntiguedad;
        private Button btnEdad;
        private Button btnPrestaciones;
        private Button btnMesesTrabajados;
    }
}
