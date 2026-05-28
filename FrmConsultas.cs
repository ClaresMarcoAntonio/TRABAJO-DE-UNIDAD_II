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
    public partial class FrmConsultas : Form
    {
        private List<ConvalidacionRegistro> listaConvalidaciones = new List<ConvalidacionRegistro>();

        public FrmConsultas()
        {
            InitializeComponent();
            ConfigurarFormulario();
            CargarConsultas();
        }

        private void ConfigurarFormulario()
        {
            btnRegistro.Click += btnRegistro_Click;
            btnGestion.Click += btnGestion_Click;
            btnBusqueda.Click += btnBusqueda_Click;
            btnConsultas.Click += btnConsultas_Click;
            btnGraficos.Click += btnGraficos_Click;

            ConfigurarTabla(dgvConvalidaciones);
            ConfigurarTabla(dgvConvalidacionesPorSemestre);
            ConfigurarTabla(dgvConvalidacionesPorPais);
            ConfigurarTabla(dgvConvalidacionesPorUniversidad);
            ConfigurarTabla(dgvConvalidacionesPorEstudiane);
        }

        private void ConfigurarTabla(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarConsultas()
        {
            listaConvalidaciones = ArchivoRegistro.LeerConvalidaciones();

            MostrarResumen();
            MostrarConvalidacionesPorAnio();
            MostrarConvalidacionesPorSemestre();
            MostrarConvalidacionesPorPais();
            MostrarConvalidacionesPorUniversidad();
            MostrarConvalidacionesPorEstudiante();
        }

        private void MostrarResumen()
        {
            int total = listaConvalidaciones.Count;

            int semestreI = listaConvalidaciones
                .Count(c => NormalizarSemestre(c.Semestre) == "I");

            int semestreII = listaConvalidaciones
                .Count(c => NormalizarSemestre(c.Semestre) == "II");

            int paisesDistintos = listaConvalidaciones
                .Select(c => c.Pais.Trim().ToUpper())
                .Distinct()
                .Count();

            lblTotalConvalidaciones.Text = total.ToString();
            lblSemestreI.Text = semestreI.ToString();
            lblSemestreII.Text = semestreII.ToString();
            lblPaisesDistintos.Text = paisesDistintos.ToString();
        }

        private void MostrarConvalidacionesPorAnio()
        {
            dgvConvalidaciones.Rows.Clear();

            var consulta = listaConvalidaciones
                .GroupBy(c => c.Anio)
                .Select(g => new
                {
                    Anio = g.Key,
                    Total = g.Count()
                })
                .OrderBy(x => x.Anio);

            foreach (var item in consulta)
            {
                dgvConvalidaciones.Rows.Add(
                    item.Anio,
                    item.Total
                );
            }
        }

        private void MostrarConvalidacionesPorSemestre()
        {
            dgvConvalidacionesPorSemestre.Rows.Clear();

            var consulta = listaConvalidaciones
                .GroupBy(c => NormalizarSemestre(c.Semestre))
                .Select(g => new
                {
                    Semestre = g.Key,
                    Total = g.Count()
                })
                .OrderBy(x => x.Semestre);

            foreach (var item in consulta)
            {
                dgvConvalidacionesPorSemestre.Rows.Add(
                    item.Semestre,
                    item.Total
                );
            }
        }

        private void MostrarConvalidacionesPorPais()
        {
            dgvConvalidacionesPorPais.Rows.Clear();

            var consulta = listaConvalidaciones
                .GroupBy(c => c.Pais)
                .Select(g => new
                {
                    Pais = g.Key,
                    Total = g.Count()
                })
                .OrderByDescending(x => x.Total);

            foreach (var item in consulta)
            {
                dgvConvalidacionesPorPais.Rows.Add(
                    item.Pais,
                    item.Total
                );
            }
        }

        private void MostrarConvalidacionesPorUniversidad()
        {
            dgvConvalidacionesPorUniversidad.Rows.Clear();

            var consulta = listaConvalidaciones
                .GroupBy(c => c.UniversidadExtranjera)
                .Select(g => new
                {
                    Universidad = g.Key,
                    Total = g.Count()
                })
                .OrderByDescending(x => x.Total);

            foreach (var item in consulta)
            {
                dgvConvalidacionesPorUniversidad.Rows.Add(
                    item.Universidad,
                    item.Total
                );
            }
        }

        private void MostrarConvalidacionesPorEstudiante()
        {
            dgvConvalidacionesPorEstudiane.Rows.Clear();

            var consulta = listaConvalidaciones
                .GroupBy(c => c.NombreEstudiante)
                .Select(g => new
                {
                    Estudiante = g.Key,
                    Total = g.Count()
                })
                .OrderByDescending(x => x.Total);

            foreach (var item in consulta)
            {
                dgvConvalidacionesPorEstudiane.Rows.Add(
                    item.Estudiante,
                    item.Total
                );
            }
        }

        private string NormalizarSemestre(string semestre)
        {
            if (string.IsNullOrWhiteSpace(semestre))
                return "Sin semestre";

            string valor = semestre.Trim().ToUpper();

            valor = valor.Replace("SEMESTRE", "").Trim();

            if (valor == "1" || valor == "I")
                return "I";

            if (valor == "2" || valor == "II")
                return "II";

            return semestre;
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

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<Form1>();
        }

        private void btnGestion_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmGestion>();
        }

        private void btnBusqueda_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmBusqueda>();
        }

        private void btnConsultas_Click(object sender, EventArgs e)
        {
            CargarConsultas();
        }

        private void btnGraficos_Click(object sender, EventArgs e)
        {
            AbrirFormularioUnico<FrmGraficos>();
        }
    }
}