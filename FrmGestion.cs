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
    public partial class FrmGestion : Form
    {
        private List<CursoUPTCompleto> listaCursos = new List<CursoUPTCompleto>();
        private int filaSeleccionada = -1;

        public FrmGestion()
        {
            InitializeComponent();
            ConfigurarFormulario();
            CargarCursos();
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

            // Limpiar todos los eventos posibles de botones principales
            btnAgregar.Click -= btnAgregar_Click;
            btnAgregar.Click -= btnModificar_Click;
            btnAgregar.Click -= btnEliminar_Click;
            btnAgregar.Click -= btnGuardar_Click;
            btnAgregar.Click -= btnLimpiar_Click;

            btnModificar.Click -= btnAgregar_Click;
            btnModificar.Click -= btnModificar_Click;
            btnModificar.Click -= btnEliminar_Click;
            btnModificar.Click -= btnGuardar_Click;
            btnModificar.Click -= btnLimpiar_Click;

            btnEliminar.Click -= btnAgregar_Click;
            btnEliminar.Click -= btnModificar_Click;
            btnEliminar.Click -= btnEliminar_Click;
            btnEliminar.Click -= btnGuardar_Click;
            btnEliminar.Click -= btnLimpiar_Click;

            btnGuardar.Click -= btnAgregar_Click;
            btnGuardar.Click -= btnModificar_Click;
            btnGuardar.Click -= btnEliminar_Click;
            btnGuardar.Click -= btnGuardar_Click;
            btnGuardar.Click -= btnLimpiar_Click;

            btnLimpiar.Click -= btnAgregar_Click;
            btnLimpiar.Click -= btnModificar_Click;
            btnLimpiar.Click -= btnEliminar_Click;
            btnLimpiar.Click -= btnGuardar_Click;
            btnLimpiar.Click -= btnLimpiar_Click;

            // Asignar eventos correctos
            btnAgregar.Click += btnAgregar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            // Tabla
            dgvConvalidaciones.AllowUserToAddRows = false;
            dgvConvalidaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConvalidaciones.MultiSelect = false;

            dgvConvalidaciones.CellClick -= dgvConvalidaciones_CellClick;
            dgvConvalidaciones.CellClick += dgvConvalidaciones_CellClick;

            // Calcular TH automáticamente
            textBox3.TextChanged -= Horas_TextChanged;
            textBox4.TextChanged -= Horas_TextChanged;

            textBox3.TextChanged += Horas_TextChanged;
            textBox4.TextChanged += Horas_TextChanged;

            textBox5.ReadOnly = true;
        }

        private void CargarCursos()
        {
            listaCursos = ArchivoCursosGestion.LeerCursos();
            MostrarCursos();
        }

        private void MostrarCursos()
        {
            dgvConvalidaciones.Rows.Clear();

            foreach (CursoUPTCompleto curso in listaCursos)
            {
                dgvConvalidaciones.Rows.Add(
                    curso.Codigo,
                    curso.Nombre,
                    curso.Ciclo,
                    curso.HT.ToString("0.##"),
                    curso.HP.ToString("0.##"),
                    curso.TH.ToString("0.##"),
                    curso.Creditos.ToString("0.##"),
                    curso.Prerequisito
                );
            }

            filaSeleccionada = -1;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            CursoUPTCompleto curso = ObtenerDatosFormulario();

            if (curso == null)
                return;

            listaCursos.Add(curso);
            MostrarCursos();
            LimpiarCampos();

            MessageBox.Show("Curso agregado correctamente.", "Registro",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada < 0)
            {
                MessageBox.Show("Seleccione un curso de la tabla para modificar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CursoUPTCompleto curso = ObtenerDatosFormulario();

            if (curso == null)
                return;

            listaCursos[filaSeleccionada] = curso;
            MostrarCursos();
            LimpiarCampos();

            MessageBox.Show("Curso modificado correctamente.", "Modificación",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (filaSeleccionada < 0)
            {
                MessageBox.Show("Seleccione un curso de la tabla para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar este curso?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                listaCursos.RemoveAt(filaSeleccionada);
                MostrarCursos();
                LimpiarCampos();

                MessageBox.Show("Curso eliminado correctamente.", "Eliminación",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            ArchivoCursosGestion.GuardarCursos(listaCursos);

            MessageBox.Show("Cursos guardados correctamente en archivo.", "Guardar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvConvalidaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= listaCursos.Count)
                return;

            filaSeleccionada = e.RowIndex;

            CursoUPTCompleto curso = listaCursos[filaSeleccionada];

            txtCodigo.Text = curso.Codigo;
            textBox1.Text = curso.Nombre;
            textBox2.Text = curso.Ciclo;
            textBox3.Text = curso.HT.ToString("0.##");
            textBox4.Text = curso.HP.ToString("0.##");
            textBox5.Text = curso.TH.ToString("0.##");
            textBox6.Text = curso.Creditos.ToString("0.##");
            textBox7.Text = curso.Prerequisito;
        }

        private CursoUPTCompleto ObtenerDatosFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox6.Text))
            {
                MessageBox.Show("Complete los datos obligatorios del curso.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            double ht;
            double hp;
            double creditos;

            if (!LeerDouble(textBox3.Text, out ht))
            {
                MessageBox.Show("HT debe ser un número válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return null;
            }

            if (!LeerDouble(textBox4.Text, out hp))
            {
                MessageBox.Show("HP debe ser un número válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return null;
            }

            if (!LeerDouble(textBox6.Text, out creditos))
            {
                MessageBox.Show("Créditos debe ser un número válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox6.Focus();
                return null;
            }

            double th = ht + hp;
            textBox5.Text = th.ToString("0.##");

            CursoUPTCompleto curso = new CursoUPTCompleto();

            curso.Codigo = txtCodigo.Text.Trim();
            curso.Nombre = textBox1.Text.Trim();
            curso.Ciclo = textBox2.Text.Trim();
            curso.HT = ht;
            curso.HP = hp;
            curso.TH = th;
            curso.Creditos = creditos;
            curso.Prerequisito = textBox7.Text.Trim();

            return curso;
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();

            filaSeleccionada = -1;
            dgvConvalidaciones.ClearSelection();

            txtCodigo.Focus();
        }

        private void Horas_TextChanged(object sender, EventArgs e)
        {
            double ht;
            double hp;

            if (LeerDouble(textBox3.Text, out ht) && LeerDouble(textBox4.Text, out hp))
            {
                textBox5.Text = (ht + hp).ToString("0.##");
            }
            else
            {
                textBox5.Clear();
            }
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
            // Ya estás en Gestión de Cursos UPT.
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmConsultas>();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmBusqueda>();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmGraficos>();
        }
    }
}
