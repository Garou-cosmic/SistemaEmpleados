using System.Drawing.Drawing2D;
using System.Globalization;

namespace SistemaEmpleados
{
    public partial class Form1 : Form
    {
        // Límite superior permitido para el salario básico
        private const decimal SALARIO_MAXIMO = 100_000_000m;

        // Año mínimo aceptado en fechas de nacimiento e ingreso
        private const int ANIO_MINIMO = 1900;

        // Estados posibles del avatar según el género ingresado
        private enum TipoAvatar
        {
            SinDefinir = 0,
            Masculino = 1,
            Femenino = 2
        }

        // Instancia actual del empleado guardado (null hasta que se registre uno válido)
        private Empleado? empleado;

        // Inicializa controles, aplica el estilo visual y dibuja el avatar inicial
        public Form1()
        {
            InitializeComponent();
            AplicarEstilo();
            ActualizarFoto();
        }

        // Libera la imagen del PictureBox al cerrar el formulario para evitar fugas de memoria GDI+
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            picFoto.Image?.Dispose();
            picFoto.Image = null;
            base.OnFormClosed(e);
        }

        // Configura colores, fuentes, textos guía y estilos de controles del formulario
        private void AplicarEstilo()
        {
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(248, 250, 252);

            // Estilo del encabezado principal
            lblTitulo.BackColor = Color.FromArgb(15, 118, 110);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            // Colores de fondo por sección
            grpDatos.BackColor = Color.FromArgb(240, 253, 250);
            grpFoto.BackColor = Color.FromArgb(239, 246, 255);
            grpSalario.BackColor = Color.FromArgb(255, 251, 235);
            grpCalculos.BackColor = Color.FromArgb(239, 246, 255);

            // Textos de ayuda cuando los campos están vacíos
            txtNombre.PlaceholderText = "Ej. John";
            txtApellido.PlaceholderText = "Ej. Ortiz";
            txtGenero.PlaceholderText = "m / f";
            txtNacimiento.PlaceholderText = "día/mes/año. Ej. 23/7/1984";
            txtIngreso.PlaceholderText = "día/mes/año. Ej. 19/11/2005";
            txtSalario.PlaceholderText = "Solo números. Ej. 57000";

            // Restringe el género a un carácter centrado
            txtGenero.MaxLength = 1;
            txtGenero.TextAlign = HorizontalAlignment.Center;

            // Configura el visor de foto y su etiqueta descriptiva
            picFoto.SizeMode = PictureBoxSizeMode.StretchImage;
            picFoto.BorderStyle = BorderStyle.FixedSingle;
            lblGeneroFoto.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblGeneroFoto.TextAlign = ContentAlignment.MiddleCenter;

            // Aplica apariencia de solo lectura a las cajas de resultados
            EstilizarResultado(txtEdad, Color.FromArgb(219, 234, 254));
            EstilizarResultado(txtAntiguedad, Color.FromArgb(237, 233, 254));
            EstilizarResultado(txtPrestaciones, Color.FromArgb(220, 252, 231));

            // Aplica estilo plano y color a cada botón de acción
            EstilizarBoton(btnGuardar, Color.FromArgb(15, 118, 110));
            EstilizarBoton(btnModificar, Color.FromArgb(217, 119, 6));
            EstilizarBoton(btnEdad, Color.FromArgb(37, 99, 235));
            EstilizarBoton(btnAntiguedad, Color.FromArgb(109, 40, 217));
            EstilizarBoton(btnPrestaciones, Color.FromArgb(22, 163, 74));
        }

        // Da formato visual uniforme a un botón
        private static void EstilizarBoton(Button boton, Color color)
        {
            boton.BackColor = color;
            boton.ForeColor = Color.White;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;
        }

        // Configura una caja de texto para mostrar resultados sin edición manual
        private static void EstilizarResultado(TextBox caja, Color color)
        {
            caja.ReadOnly = true;
            caja.BackColor = color;
            caja.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            caja.TextAlign = HorizontalAlignment.Center;
        }

        // Guarda el empleado si todas las validaciones pasan y notifica al usuario
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!GuardarEmpleado())
            {
                return;
            }

            MessageBox.Show(
                "La información del empleado fue admitida.",
                "Empleado guardado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Valida los campos del formulario, crea el objeto Empleado y limpia cálculos previos
        private bool GuardarEmpleado()
        {
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string genero = txtGenero.Text.Trim().ToLowerInvariant();

            // Verifica que ningún campo quede vacío o solo con espacios
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(genero) ||
                string.IsNullOrWhiteSpace(txtNacimiento.Text) ||
                string.IsNullOrWhiteSpace(txtIngreso.Text) ||
                string.IsNullOrWhiteSpace(txtSalario.Text))
            {
                MostrarError("Completa todos los datos del empleado.");
                return false;
            }

            // Valida que nombre y apellido contengan únicamente letras y espacios
            if (!SoloLetras(nombre) || !SoloLetras(apellido))
            {
                MostrarError("El nombre y el apellido solo pueden tener letras.");
                return false;
            }

            // Valida que el género sea exactamente 'm' o 'f'
            if (genero is not ("m" or "f"))
            {
                MostrarError("El género debe ser m (masculino) o f (femenino).");
                return false;
            }

            // Parsea y valida tanto la fecha de nacimiento como la de ingreso
            if (!LeerFecha(txtNacimiento.Text, "fecha de nacimiento", out DateTime nacimiento) ||
                !LeerFecha(txtIngreso.Text, "fecha de ingreso", out DateTime ingreso))
            {
                return false;
            }

            // Evita que la fecha de ingreso sea anterior o igual al nacimiento
            if (ingreso <= nacimiento)
            {
                MostrarError("La fecha de ingreso debe ser posterior a la fecha de nacimiento.");
                return false;
            }

            // Valida y convierte el salario ingresado
            if (!LeerSalario(txtSalario.Text, out decimal salario))
            {
                return false;
            }

            // Traduce 'm'/'f' a las constantes de género de la clase Empleado
            char sexo = genero == "f" ? Empleado.FEMENINO : Empleado.MASCULINO;
            empleado = new Empleado(nombre, apellido, sexo, AFecha(nacimiento), AFecha(ingreso), salario);

            LimpiarCalculos();
            return true;
        }

        // se actualiza el salario del empleado guardado y borra el cálculo anterior de prestaciones
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!TryObtenerEmpleado(out Empleado empActual) || !LeerSalario(txtSalario.Text, out decimal nuevoSalario))
            {
                return;
            }

            empActual.SetSalarioBasico(nuevoSalario);
            txtPrestaciones.Clear();

            MessageBox.Show(
                $"Nuevo salario básico: ${empActual.GetSalarioBasico():N0}\n" +
                "Presiona Calcular Prestaciones para ver el valor actualizado.",
                "Salario modificado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Calcula y muestra la edad actual del empleado
        private void btnEdad_Click(object sender, EventArgs e)
        {
            EjecutarCalculo(emp =>
            {
                int edad = emp.CalcularEdad(Fecha.Hoy());
                txtEdad.Text = $"{edad} años";
            });
        }

        // Calcula y muestra la antigüedad actual del empleado
        private void btnAntiguedad_Click(object sender, EventArgs e)
        {
            EjecutarCalculo(emp =>
            {
                int antiguedad = emp.CalcularAntiguedad(Fecha.Hoy());
                txtAntiguedad.Text = $"{antiguedad} años";
            });
        }

        // Calcula y muestra las prestaciones actuales del empleado con formato de moneda
        private void btnPrestaciones_Click(object sender, EventArgs e)
        {
            EjecutarCalculo(emp =>
            {
                decimal prestaciones = emp.CalcularPrestaciones(Fecha.Hoy());
                txtPrestaciones.Text = $"${prestaciones:N0}";
            });
        }

        // aqui se comprueba que exista un empleado antes de ejecutar cualquier cálculo
        private void EjecutarCalculo(Action<Empleado> accion)
        {
            if (!TryObtenerEmpleado(out Empleado empActual))
            {
                return;
            }

            accion(empActual);
        }

        // Refresca el avatar cada vez que cambia el texto del campo género
        private void txtGenero_TextChanged(object sender, EventArgs e)
        {
            ActualizarFoto();
        }

        private void ActualizarFoto()
        {
            string genero = txtGenero.Text.Trim().ToLowerInvariant();

            TipoAvatar tipo = genero switch
            {
                "m" => TipoAvatar.Masculino,
                "f" => TipoAvatar.Femenino,
                _ => TipoAvatar.SinDefinir
            };

            lblGeneroFoto.Text = tipo switch
            {
                TipoAvatar.Masculino => "Masculino",
                TipoAvatar.Femenino => "Femenino",
                _ => "Sin definir"
            };

            // se guarda la imagen previa para liberarla después de asignar la nueva
            Image? anterior = picFoto.Image;
            picFoto.Image = CrearAvatar(tipo);
            anterior?.Dispose();
        }

        // se dibuja un avatar vectorial en un Bitmap según el tipo de género
        private static Bitmap CrearAvatar(TipoAvatar tipo)
        {
            Bitmap imagen = new(140, 160);

            Color fondo;
            Color ropa;
            Color cabello = Color.FromArgb(31, 41, 55);
            Color piel = Color.FromArgb(252, 211, 170);
            Color oscuro = Color.FromArgb(31, 41, 55);

            // la paleta de colores según el estado del avatar
            switch (tipo)
            {
                case TipoAvatar.Masculino:
                    fondo = Color.FromArgb(219, 234, 254);
                    ropa = Color.FromArgb(37, 99, 235);
                    break;

                case TipoAvatar.Femenino:
                    fondo = Color.FromArgb(252, 231, 243);
                    ropa = Color.FromArgb(219, 39, 119);
                    cabello = Color.FromArgb(120, 53, 15);
                    break;

                default:
                    fondo = Color.FromArgb(229, 231, 235);
                    ropa = Color.FromArgb(156, 163, 175);
                    piel = Color.FromArgb(209, 213, 219);
                    break;
            }

            // aqui se dibuja las capas en orden de fondo a frente
            using Graphics g = Graphics.FromImage(imagen);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(fondo);

            if (tipo == TipoAvatar.Femenino)
            {
                PintarElipse(g, cabello, 30, 22, 80, 100);
            }

            PintarElipse(g, ropa, 10, 112, 120, 100);
            PintarElipse(g, piel, 40, 30, 60, 70);

            if (tipo == TipoAvatar.Femenino)
            {
                PintarElipse(g, cabello, 38, 26, 64, 30);
            }
            else if (tipo == TipoAvatar.Masculino)
            {
                PintarElipse(g, cabello, 40, 26, 60, 28);
            }

            // aqui se dibuja ojos y sonrisa solo cuando hay un género definido
            if (tipo != TipoAvatar.SinDefinir)
            {
                PintarElipse(g, oscuro, 55, 62, 7, 7);
                PintarElipse(g, oscuro, 78, 62, 7, 7);

                using Pen sonrisa = new(oscuro, 2);
                g.DrawArc(sonrisa, 58, 72, 24, 14, 0, 180);
            }

            return imagen;
        }

        // Rellena una elipse de un color dado sobre el contexto gráfico
        private static void PintarElipse(Graphics g, Color color, int x, int y, int ancho, int alto)
        {
            using SolidBrush pincel = new(color);
            g.FillEllipse(pincel, x, y, ancho, alto);
        }

        // Obtiene el empleado actual o muestra un aviso si aún no se ha guardado ninguno
        private bool TryObtenerEmpleado(out Empleado empActual)
        {
            if (empleado is null)
            {
                MostrarError("Primero guarda los datos de un empleado.");
                empActual = null!;
                return false;
            }

            empActual = empleado;
            return true;
        }

        // Limpia los campos donde se muestran los resultados calculados
        private void LimpiarCalculos()
        {
            txtEdad.Clear();
            txtAntiguedad.Clear();
            txtPrestaciones.Clear();
        }

        // Muestra un cuadro de advertencia estándar con el mensaje indicado
        private static void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Convierte un DateTime al tipo personalizado Fecha de la interfaz del empleado
        private static Fecha AFecha(DateTime fecha)
        {
            return new Fecha(fecha.Day, fecha.Month, fecha.Year);
        }

        // Valida que una fecha tenga formato día/mes/año, no sea futura y esté dentro del rango permitido
        private static bool LeerFecha(string texto, string nombreCampo, out DateTime fecha)
        {
            fecha = default;

            if (!DateTime.TryParseExact(
                    texto.Trim(),
                    "d/M/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out fecha))
            {
                MostrarError($"La {nombreCampo} no es válida.\nUsa el formato día/mes/año. Ejemplo: 23/7/1984");
                return false;
            }

            if (fecha.Date > DateTime.Today)
            {
                MostrarError($"La {nombreCampo} no puede ser una fecha futura.");
                return false;
            }

            if (fecha.Year < ANIO_MINIMO)
            {
                MostrarError($"La {nombreCampo} debe ser del año {ANIO_MINIMO} en adelante.");
                return false;
            }

            return true;
        }

        // Comprueba que todos los caracteres de un texto sean letras o espacios
        private static bool SoloLetras(string texto)
        {
            foreach (char caracter in texto)
            {
                if (!char.IsLetter(caracter) && caracter != ' ')
                {
                    return false;
                }
            }

            return true;
        }

        // Valida que el salario sea numérico, positivo y no supere el máximo permitido
        private static bool LeerSalario(string texto, out decimal salario)
        {
            salario = 0;

            if (string.IsNullOrWhiteSpace(texto))
            {
                MostrarError("Escribe el salario.");
                return false;
            }

            if (!decimal.TryParse(texto.Trim(), NumberStyles.None, CultureInfo.CurrentCulture, out salario))
            {
                MostrarError("Escribe solo números, sin puntos ni comas. Ejemplo: 2500000");
                return false;
            }

            if (salario <= 0 || salario > SALARIO_MAXIMO)
            {
                MostrarError($"El salario debe ser mayor que cero y no superar ${SALARIO_MAXIMO:N0}.");
                return false;
            }

            return true;
        }

        private void btnMesesTrabajados_Click(object sender, EventArgs e)
        {
            if (!TryObtenerEmpleado(out Empleado empActual))
            {
                return;
            }

            Vacaciones vacaciones = new Vacaciones(empActual);
            vacaciones.CalcularMesesTrabajados();
        }
    }
}