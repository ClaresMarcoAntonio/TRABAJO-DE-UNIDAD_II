using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Sistema_de_Convalidación_de_Notas_y_Cursos
{
    public partial class FrmGraficos : Form
    {
        private List<ConvalidacionRegistro> listaConvalidaciones = new List<ConvalidacionRegistro>();

        public FrmGraficos()
        {
            InitializeComponent();
            ConfigurarFormulario();
            CargarGraficos();
        }

        private void ConfigurarFormulario()
        {
            btnRegistro.Click += btnRegistro_Click;
            btnGestion.Click += btnGestion_Click;
            btnBusqueda.Click += btnBusqueda_Click;
            btnConsultas.Click += btnConsultas_Click;
            btnGraficos.Click += btnGraficos_Click;
        }

        private void CargarGraficos()
        {
            listaConvalidaciones = ArchivoRegistro.LeerConvalidaciones();

            GraficoPorPais();
            GraficoPorAnio();
            GraficoPorUniversidad();
            GraficoPorEstudiante();
        }

        private void LimpiarGrafico(Chart chart)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Titles.Clear();
            chart.Legends.Clear();

            ChartArea area = new ChartArea("AreaPrincipal");
            chart.ChartAreas.Add(area);

            chart.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisX.Interval = 1;
        }

        private void MostrarSinDatos(Chart chart, string titulo)
        {
            LimpiarGrafico(chart);

            chart.Titles.Add(titulo);
            chart.Titles.Add("No hay datos registrados.");

            Series serie = new Series("Sin datos");
            serie.ChartType = SeriesChartType.Column;
            serie.IsValueShownAsLabel = true;
            serie.Points.AddXY("Sin datos", 0);

            chart.Series.Add(serie);
        }

        private void GraficoPorPais()
        {
            if (listaConvalidaciones.Count == 0)
            {
                MostrarSinDatos(chartPais, "CONVALIDACIONES POR PAÍS");
                return;
            }

            LimpiarGrafico(chartPais);

            chartPais.Titles.Add("CONVALIDACIONES POR PAÍS");

            Series serie = new Series("País");
            serie.ChartType = SeriesChartType.Column;
            serie.IsValueShownAsLabel = true;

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
                serie.Points.AddXY(item.Pais, item.Total);
            }

            chartPais.Series.Add(serie);
        }

        private void GraficoPorAnio()
        {
            if (listaConvalidaciones.Count == 0)
            {
                MostrarSinDatos(chartAnio, "CONVALIDACIONES POR AÑO");
                return;
            }

            LimpiarGrafico(chartAnio);

            chartAnio.Titles.Add("CONVALIDACIONES POR AÑO");

            Series serie = new Series("Año");
            serie.ChartType = SeriesChartType.Column;
            serie.IsValueShownAsLabel = true;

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
                serie.Points.AddXY(item.Anio.ToString(), item.Total);
            }

            chartAnio.Series.Add(serie);
        }

        private void GraficoPorUniversidad()
        {
            if (listaConvalidaciones.Count == 0)
            {
                MostrarSinDatos(chartUniversidad, "DISTRIBUCIÓN POR UNIVERSIDAD");
                return;
            }

            LimpiarGrafico(chartUniversidad);

            chartUniversidad.Titles.Add("DISTRIBUCIÓN POR UNIVERSIDAD");

            Legend leyenda = new Legend();
            leyenda.Docking = Docking.Right;
            chartUniversidad.Legends.Add(leyenda);

            Series serie = new Series("Universidades");
            serie.ChartType = SeriesChartType.Doughnut;
            serie.IsValueShownAsLabel = true;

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
                serie.Points.AddXY(item.Universidad, item.Total);
            }

            chartUniversidad.Series.Add(serie);
        }

        private void GraficoPorEstudiante()
        {
            if (listaConvalidaciones.Count == 0)
            {
                MostrarSinDatos(chartEstudiante, "CONVALIDACIONES POR ESTUDIANTE");
                return;
            }

            LimpiarGrafico(chartEstudiante);

            chartEstudiante.Titles.Add("CONVALIDACIONES POR ESTUDIANTE");

            Series serie = new Series("Estudiantes");
            serie.ChartType = SeriesChartType.Bar;
            serie.IsValueShownAsLabel = true;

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
                serie.Points.AddXY(item.Estudiante, item.Total);
            }

            chartEstudiante.Series.Add(serie);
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
            AbrirFormularioUnico<FrmConsultas>();
        }

        private void btnGraficos_Click(object sender, EventArgs e)
        {
            CargarGraficos();
        }
    }
}