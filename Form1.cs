using System;
using System.Globalization;
using System.Windows.Forms;

namespace BoletinCalificaciones
{
    public partial class Form1 : Form
    {
        // Constantes solicitadas para evitar valores fijos repetidos
        private const double NOTA_APROBADA = 70.0;
        private const double NOTA_RECUPERACION = 60.0;
        private const double NOTA_MINIMA = 0.0;
        private const double NOTA_MAXIMA = 100.0;
        private const int CANTIDAD_PERIODOS = 4;

        // Variables a nivel de formulario (contadores y acumuladores)
        private int totalAsignaturas = 0;
        private int aprobadas = 0;
        private int enRecuperacion = 0;
        private int reprobadas = 0;
        private double sumaPromedios = 0.0;

        public Form1()
        {
            InitializeComponent();
            InicializarFormulario();
        }

        // Carga las asignaturas requeridas y restablece el formulario al estado inicial
        private void InicializarFormulario()
        {
            cmbAsignatura.Items.Clear();
            cmbAsignatura.Items.AddRange(new object[]
            {
                "Matemática",
                "Lengua Española",
                "Ciencias Naturales",
                "Inglés",
                "Informática"
            });

            ReiniciarEstado();
        }

        // Deja todos los campos, listas, etiquetas y acumuladores como al iniciar
        private void ReiniciarEstado()
        {
            txtEstudiante.Clear();
            rdbMatutina.Checked = false;
            rdbVespertina.Checked = false;

            cmbAsignatura.SelectedIndex = -1;
            cmbAsignatura.Text = "Seleccione una asignatura";

            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();

            chkAsistencia.Checked = true;
            lstBoletin.Items.Clear();

            totalAsignaturas = 0;
            aprobadas = 0;
            enRecuperacion = 0;
            reprobadas = 0;
            sumaPromedios = 0.0;

            lblPromedioGeneral.Text = "0.00";
            lblAprobadas.Text = "0";
            lblRecuperacion.Text = "0";
            lblReprobadas.Text = "0";
            lblSituacion.Text = "-";

            txtEstudiante.Focus();
        }

        // Valida y convierte una calificación de texto a double dentro del rango permitido (0 a 100)
        private bool IntentarLeerNota(string texto, out double nota)
        {
            nota = 0.0;
            string normalizado = texto.Trim().Replace(',', '.');

            if (!double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out nota))
            {
                return false;
            }

            if (double.IsNaN(nota) || double.IsInfinity(nota))
            {
                return false;
            }

            return nota >= NOTA_MINIMA && nota <= NOTA_MAXIMA;
        }

        // Evento Click de btnRegistrar: valida entradas, calcula promedio y situación de la asignatura,
        // agrega el resultado al ListBox y actualiza los contadores y acumuladores.
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del estudiante.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstudiante.Focus();
                return;
            }

            if (!rdbMatutina.Checked && !rdbVespertina.Checked)
            {
                MessageBox.Show("Debe seleccionar una tanda (Matutina o Vespertina).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbAsignatura.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una asignatura.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAsignatura.Focus();
                return;
            }

            if (!IntentarLeerNota(txtP1.Text, out double p1))
            {
                MessageBox.Show("Ingrese una calificación numérica válida (0 a 100) para P1.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtP1.Focus();
                return;
            }

            if (!IntentarLeerNota(txtP2.Text, out double p2))
            {
                MessageBox.Show("Ingrese una calificación numérica válida (0 a 100) para P2.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtP2.Focus();
                return;
            }

            if (!IntentarLeerNota(txtP3.Text, out double p3))
            {
                MessageBox.Show("Ingrese una calificación numérica válida (0 a 100) para P3.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtP3.Focus();
                return;
            }

            if (!IntentarLeerNota(txtP4.Text, out double p4))
            {
                MessageBox.Show("Ingrese una calificación numérica válida (0 a 100) para P4.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtP4.Focus();
                return;
            }

            double promedio = (p1 + p2 + p3 + p4) / CANTIDAD_PERIODOS;

            string situacionAsignatura;
            if (!chkAsistencia.Checked)
            {
                situacionAsignatura = "Reprobada por asistencia";
                reprobadas++;
            }
            else if (promedio >= NOTA_APROBADA)
            {
                situacionAsignatura = "Aprobada";
                aprobadas++;
            }
            else if (promedio >= NOTA_RECUPERACION)
            {
                situacionAsignatura = "En recuperación";
                enRecuperacion++;
            }
            else
            {
                situacionAsignatura = "Reprobada";
                reprobadas++;
            }

            totalAsignaturas++;
            sumaPromedios += promedio;

            string asignatura = cmbAsignatura.SelectedItem.ToString()!;
            string promedioTexto = promedio.ToString("0.00", CultureInfo.InvariantCulture);
            lstBoletin.Items.Add($"{asignatura} · {promedioTexto} · {situacionAsignatura}");

            // Prepara los controles de asignatura para el siguiente registro
            cmbAsignatura.SelectedIndex = -1;
            cmbAsignatura.Text = "Seleccione una asignatura";
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            chkAsistencia.Checked = true;
            cmbAsignatura.Focus();
        }

        // Evento Click de btnResumen: valida que existan asignaturas registradas y muestra
        // el promedio general, las cantidades por situación y la situación general.
        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (totalAsignaturas == 0 || lstBoletin.Items.Count == 0)
            {
                MessageBox.Show("No hay asignaturas registradas para mostrar el resumen.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double promedioGeneral = sumaPromedios / totalAsignaturas;

            string situacionGeneral;
            if (reprobadas > 0)
            {
                situacionGeneral = "Tiene asignaturas reprobadas";
            }
            else if (enRecuperacion > 0)
            {
                situacionGeneral = "Tiene asignaturas en recuperación";
            }
            else
            {
                situacionGeneral = "Aprobó todas las asignaturas";
            }

            lblPromedioGeneral.Text = promedioGeneral.ToString("0.00", CultureInfo.InvariantCulture);
            lblAprobadas.Text = aprobadas.ToString();
            lblRecuperacion.Text = enRecuperacion.ToString();
            lblReprobadas.Text = reprobadas.ToString();
            lblSituacion.Text = situacionGeneral;
        }

        // Evento Click de btnLimpiar: restablece el formulario a su estado inicial.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ReiniciarEstado();
        }

        // Evento Click de btnSalir: cierra la aplicación.
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
