using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_de_Convalidación_de_Notas_y_Cursos
{
    public partial class FrmBusqueda : Form
    {
        private List<ConvalidacionRegistro> listaConvalidaciones = new List<ConvalidacionRegistro>();

        public FrmBusqueda()
        {
            InitializeComponent();
            ConfigurarFormulario();
            CargarDatosIniciales();
        }

        private void ConfigurarFormulario()
        {
            // Menú lateral
            button1.Click -= button1_Click;
            button2.Click -= button2_Click;
            button3.Click -= button3_Click;
            button4.Click -= button4_Click;
            button5.Click -= button5_Click;

            button1.Click += button1_Click; // Registro
            button2.Click += button2_Click; // Gestión
            button3.Click += button3_Click; // Consultas
            button4.Click += button4_Click; // Búsqueda
            button5.Click += button5_Click; // Gráficos

            // Botones de búsqueda
            btnBuscar.Click += btnBuscar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            // Tabla
            dgvConvalidaciones.AllowUserToAddRows = false;
            dgvConvalidaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConvalidaciones.MultiSelect = false;
        }

        private void CargarDatosIniciales()
        {
            CargarCombos();

            listaConvalidaciones = ArchivoRegistro.LeerConvalidaciones();

            MostrarConvalidaciones(listaConvalidaciones);
        }

        private void CargarCombos()
        {
            if (cmbPais.Items.Count == 0)
            {
                cmbPais.Items.Add("Bolivia");
                cmbPais.Items.Add("Chile");
                cmbPais.Items.Add("Argentina");
                cmbPais.Items.Add("México");
                cmbPais.Items.Add("Colombia");
                cmbPais.Items.Add("Brasil");
                cmbPais.Items.Add("España");
            }

            if (cmbSemestre.Items.Count == 0)
            {
                cmbSemestre.Items.Add("I");
                cmbSemestre.Items.Add("II");
            }

            cmbPais.SelectedIndex = -1;
            cmbSemestre.SelectedIndex = -1;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            BuscarConvalidaciones();
        }

        private void BuscarConvalidaciones()
        {
            string estudiante = txtEstudiante.Text.Trim().ToLower();
            string pais = cmbPais.Text.Trim().ToLower();
            string universidad = txtUniversidad.Text.Trim().ToLower();
            string anio = txtAnio.Text.Trim();
            string semestre = cmbSemestre.Text.Trim().ToLower();

            List<ConvalidacionRegistro> resultado = listaConvalidaciones
                .Where(c =>
                    (string.IsNullOrEmpty(estudiante) ||
                     c.NombreEstudiante.ToLower().Contains(estudiante) ||
                     c.CodigoEstudiante.ToLower().Contains(estudiante)) &&

                    (string.IsNullOrEmpty(pais) ||
                     c.Pais.ToLower().Contains(pais)) &&

                    (string.IsNullOrEmpty(universidad) ||
                     c.UniversidadExtranjera.ToLower().Contains(universidad)) &&

                    (string.IsNullOrEmpty(anio) ||
                     c.Anio.ToString() == anio) &&

                    (string.IsNullOrEmpty(semestre) ||
                     c.Semestre.ToLower() == semestre)
                )
                .ToList();

            MostrarConvalidaciones(resultado);

            if (resultado.Count == 0)
            {
                MessageBox.Show("No se encontraron convalidaciones con esos filtros.",
                    "Búsqueda",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void MostrarConvalidaciones(List<ConvalidacionRegistro> lista)
        {
            dgvConvalidaciones.Rows.Clear();

            foreach (ConvalidacionRegistro c in lista)
            {
                dgvConvalidaciones.Rows.Add(
                    c.CodigoEstudiante,
                    c.NombreEstudiante,
                    c.Pais,
                    c.UniversidadExtranjera,
                    c.Anio,
                    c.Semestre,
                    c.CursoExtranjero,
                    c.NotaExtranjera.ToString("0.##"),
                    c.CursoUPT,
                    c.NotaPeru.ToString("0.00")
                );
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFiltros();
        }

        private void LimpiarFiltros()
        {
            txtEstudiante.Clear();
            cmbPais.SelectedIndex = -1;
            txtUniversidad.Clear();
            txtAnio.Clear();
            cmbSemestre.SelectedIndex = -1;

            MostrarConvalidaciones(listaConvalidaciones);

            txtEstudiante.Focus();
        }

        private void AbrirFormularioUnico<T>() where T : Form, new()
        {
            foreach (Form formulario in Application.OpenForms)
            {
                if (formulario is T)
                {
                    formulario.Show();
                    formulario.BringToFront();
                    this.Hide();
                    return;
                }
            }

            T nuevoFormulario = new T();
            nuevoFormulario.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<Form1>();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmGestion>();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmConsultas>();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Ya estás en Búsqueda.
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmGraficos>();
        }
    }
}
