using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_de_Convalidación_de_Notas_y_Cursos
{
    public partial class Form1 : Form
    {
        private List<ConvalidacionRegistro> listaConvalidaciones = new List<ConvalidacionRegistro>();
        private int filaSeleccionada = -1;

        public Form1()
        {
            InitializeComponent();
            ConfigurarFormulario();
            CargarDatosIniciales();
        }

        private void ConfigurarFormulario()
        {
            // Evita que los eventos antiguos abran formularios duplicados
            btnAgregar.Click -= button1_Click;
            btnGestion.Click -= button2_Click;
            btnBusqueda.Click -= button4_Click;

            // Eventos principales
            btnAgregar.Click += btnAgregar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            btnGestion.Click += btnGestion_Click;
            btnBusqueda.Click += btnBusqueda_Click;
            btnConsultas.Click += btnConsultas_Click;
            btnGraficos.Click += btnGraficos_Click;
            btnRegistro.Click += btnRegistro_Click;

            dgvConvalidaciones.CellClick += dgvConvalidaciones_CellClick;
            txtNotaExtranjero.TextChanged += txtNotaExtranjero_TextChanged;
            cmbCursosUPT.SelectedIndexChanged += cmbCursosUPT_SelectedIndexChanged;

            dgvConvalidaciones.AllowUserToAddRows = false;
            dgvConvalidaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConvalidaciones.MultiSelect = false;

            txtNotaPeru.ReadOnly = true;
            txtCreditos.ReadOnly = true;
        }

        private void CargarDatosIniciales()
        {
            CargarPaises();
            CargarSemestres();
            CargarCursosUPT();

            listaConvalidaciones = ArchivoRegistro.LeerConvalidaciones();
            MostrarConvalidaciones();
        }

        private void CargarPaises()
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

            cmbPais.SelectedIndex = -1;
        }

        private void CargarSemestres()
        {
            if (cmbSemestre.Items.Count == 0)
            {
                cmbSemestre.Items.Add("I");
                cmbSemestre.Items.Add("II");
            }

            cmbSemestre.SelectedIndex = -1;
        }

        private void CargarCursosUPT()
        {
            List<CursoUPTRegistro> cursos = ArchivoRegistro.LeerCursosUPT();

            if (cursos.Count == 0)
            {
                cursos.Add(new CursoUPTRegistro("MAT101", "Matemática Básica", 4));
                cursos.Add(new CursoUPTRegistro("COM101", "Comunicación", 3));
                cursos.Add(new CursoUPTRegistro("INF101", "Informática", 3));
                cursos.Add(new CursoUPTRegistro("ADM101", "Administración General", 4));
            }

            cmbCursosUPT.DataSource = null;
            cmbCursosUPT.DataSource = cursos;
            cmbCursosUPT.DisplayMember = "Nombre";
            cmbCursosUPT.ValueMember = "Creditos";
            cmbCursosUPT.SelectedIndex = -1;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            ConvalidacionRegistro convalidacion = ObtenerDatosFormulario();

            if (convalidacion == null)
                return;

            listaConvalidaciones.Add(convalidacion);
            MostrarConvalidaciones();
            LimpiarCampos();

            MessageBox.Show("Convalidación agregada correctamente.", "Registro",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada < 0)
            {
                MessageBox.Show("Seleccione una fila para modificar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ConvalidacionRegistro convalidacion = ObtenerDatosFormulario();

            if (convalidacion == null)
                return;

            listaConvalidaciones[filaSeleccionada] = convalidacion;
            MostrarConvalidaciones();
            LimpiarCampos();

            MessageBox.Show("Convalidación modificada correctamente.", "Modificación",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada < 0)
            {
                MessageBox.Show("Seleccione una fila para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar esta convalidación?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                listaConvalidaciones.RemoveAt(filaSeleccionada);
                MostrarConvalidaciones();
                LimpiarCampos();

                MessageBox.Show("Convalidación eliminada correctamente.", "Eliminación",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            ArchivoRegistro.GuardarConvalidaciones(listaConvalidaciones);

            MessageBox.Show("Datos guardados correctamente en archivo.", "Guardar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvConvalidaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= listaConvalidaciones.Count)
                return;

            filaSeleccionada = e.RowIndex;
            ConvalidacionRegistro c = listaConvalidaciones[filaSeleccionada];

            txtCodigo.Text = c.CodigoEstudiante;
            txtNombreEstudiante.Text = c.NombreEstudiante;
            cmbPais.Text = c.Pais;
            txtUniversidadExtranjera.Text = c.UniversidadExtranjera;
            txtAño.Text = c.Anio.ToString();
            cmbSemestre.Text = c.Semestre;
            txtNombreCursoExtranjero.Text = c.CursoExtranjero;
            txtNotaExtranjero.Text = c.NotaExtranjera.ToString("0.##");
            cmbCursosUPT.Text = c.CursoUPT;
            txtCreditos.Text = c.Creditos.ToString("0.##");
            txtNotaPeru.Text = c.NotaPeru.ToString("0.00");
        }

        private void txtNotaExtranjero_TextChanged(object sender, EventArgs e)
        {
            double notaExtranjera;

            if (LeerDouble(txtNotaExtranjero.Text, out notaExtranjera))
            {
                if (notaExtranjera >= 0 && notaExtranjera <= 100)
                {
                    double notaPeru = ConvertirNotaPeru(notaExtranjera);
                    txtNotaPeru.Text = notaPeru.ToString("0.00");
                }
                else
                {
                    txtNotaPeru.Clear();
                }
            }
            else
            {
                txtNotaPeru.Clear();
            }
        }

        private void cmbCursosUPT_SelectedIndexChanged(object sender, EventArgs e)
        {
            CursoUPTRegistro curso = cmbCursosUPT.SelectedItem as CursoUPTRegistro;

            if (curso != null)
            {
                txtCreditos.Text = curso.Creditos.ToString("0.##");
            }
        }

        private ConvalidacionRegistro ObtenerDatosFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombreEstudiante.Text) ||
                string.IsNullOrWhiteSpace(cmbPais.Text) ||
                string.IsNullOrWhiteSpace(txtUniversidadExtranjera.Text) ||
                string.IsNullOrWhiteSpace(txtAño.Text) ||
                string.IsNullOrWhiteSpace(cmbSemestre.Text) ||
                string.IsNullOrWhiteSpace(txtNombreCursoExtranjero.Text) ||
                string.IsNullOrWhiteSpace(txtNotaExtranjero.Text) ||
                string.IsNullOrWhiteSpace(cmbCursosUPT.Text))
            {
                MessageBox.Show("Complete todos los campos obligatorios.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            int anio;
            if (!int.TryParse(txtAño.Text, out anio))
            {
                MessageBox.Show("El año debe ser un número válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAño.Focus();
                return null;
            }

            double notaExtranjera;
            if (!LeerDouble(txtNotaExtranjero.Text, out notaExtranjera))
            {
                MessageBox.Show("La nota extranjera debe ser numérica.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNotaExtranjero.Focus();
                return null;
            }

            if (notaExtranjera < 0 || notaExtranjera > 100)
            {
                MessageBox.Show("La nota extranjera debe estar entre 0 y 100.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNotaExtranjero.Focus();
                return null;
            }

            double creditos;
            if (!LeerDouble(txtCreditos.Text, out creditos))
            {
                creditos = 0;
            }

            double notaPeru = ConvertirNotaPeru(notaExtranjera);
            txtNotaPeru.Text = notaPeru.ToString("0.00");

            return new ConvalidacionRegistro
            {
                CodigoEstudiante = txtCodigo.Text.Trim(),
                NombreEstudiante = txtNombreEstudiante.Text.Trim(),
                Pais = cmbPais.Text.Trim(),
                UniversidadExtranjera = txtUniversidadExtranjera.Text.Trim(),
                Anio = anio,
                Semestre = cmbSemestre.Text.Trim(),
                CursoExtranjero = txtNombreCursoExtranjero.Text.Trim(),
                NotaExtranjera = notaExtranjera,
                CursoUPT = cmbCursosUPT.Text.Trim(),
                Creditos = creditos,
                NotaPeru = notaPeru
            };
        }

        private double ConvertirNotaPeru(double notaExtranjera)
        {
            // Conversión de escala extranjera 0-100 a escala peruana 0-20
            return Math.Round((notaExtranjera * 20) / 100, 2);
        }

        private bool LeerDouble(string texto, out double valor)
        {
            texto = texto.Trim().Replace(",", ".");

            return double.TryParse(
                texto,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out valor);
        }

        private void MostrarConvalidaciones()
        {
            dgvConvalidaciones.Rows.Clear();

            foreach (ConvalidacionRegistro c in listaConvalidaciones)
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
                    c.Creditos.ToString("0.##"),
                    c.NotaPeru.ToString("0.00")
                );
            }

            filaSeleccionada = -1;
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombreEstudiante.Clear();
            cmbPais.SelectedIndex = -1;
            txtUniversidadExtranjera.Clear();
            txtAño.Clear();
            cmbSemestre.SelectedIndex = -1;
            txtNombreCursoExtranjero.Clear();
            txtNotaExtranjero.Clear();
            cmbCursosUPT.SelectedIndex = -1;
            txtCreditos.Clear();
            txtNotaPeru.Clear();

            filaSeleccionada = -1;
            dgvConvalidaciones.ClearSelection();

            txtNombreEstudiante.Focus();
        }

        private void AbrirFormulario(Form formulario)
        {
            formulario.FormClosed += (s, args) =>
            {
                this.Show();
            };

            formulario.Show();
            this.Hide();
        }

        private void btnGestion_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmGestion());
        }

        private void btnBusqueda_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmBusqueda());
        }

        private void btnConsultas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmConsultas());
        }

        private void btnGraficos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmGraficos());
        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            // Ya estás en Registro de Convalidaciones.
        }

        // Eventos antiguos. Se dejan para evitar errores si siguen conectados desde el diseñador.
        private void button1_Click(object sender, EventArgs e)
        {
            btnAgregar_Click(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            btnGestion_Click(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            btnBusqueda_Click(sender, e);
        }
    }
}
