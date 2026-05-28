using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Sistema_de_Convalidación_de_Notas_y_Cursos
{
    public class ConvalidacionRegistro
    {
        public string CodigoEstudiante { get; set; }
        public string NombreEstudiante { get; set; }
        public string Pais { get; set; }
        public string UniversidadExtranjera { get; set; }
        public int Anio { get; set; }
        public string Semestre { get; set; }
        public string CursoExtranjero { get; set; }
        public double NotaExtranjera { get; set; }
        public string CursoUPT { get; set; }
        public double Creditos { get; set; }
        public double NotaPeru { get; set; }

        public string ConvertirALinea()
        {
            return CodigoEstudiante + "|" +
                   NombreEstudiante + "|" +
                   Pais + "|" +
                   UniversidadExtranjera + "|" +
                   Anio + "|" +
                   Semestre + "|" +
                   CursoExtranjero + "|" +
                   NotaExtranjera.ToString(CultureInfo.InvariantCulture) + "|" +
                   CursoUPT + "|" +
                   Creditos.ToString(CultureInfo.InvariantCulture) + "|" +
                   NotaPeru.ToString(CultureInfo.InvariantCulture);
        }

        public static ConvalidacionRegistro DesdeLinea(string linea)
        {
            string[] p = linea.Split('|');

            if (p.Length < 11)
                return null;

            return new ConvalidacionRegistro
            {
                CodigoEstudiante = p[0],
                NombreEstudiante = p[1],
                Pais = p[2],
                UniversidadExtranjera = p[3],
                Anio = int.Parse(p[4]),
                Semestre = p[5],
                CursoExtranjero = p[6],
                NotaExtranjera = double.Parse(p[7], CultureInfo.InvariantCulture),
                CursoUPT = p[8],
                Creditos = double.Parse(p[9], CultureInfo.InvariantCulture),
                NotaPeru = double.Parse(p[10], CultureInfo.InvariantCulture)
            };
        }
    }

    public class CursoUPTRegistro
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public double Creditos { get; set; }

        public CursoUPTRegistro()
        {
        }

        public CursoUPTRegistro(string codigo, string nombre, double creditos)
        {
            Codigo = codigo;
            Nombre = nombre;
            Creditos = creditos;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }

    public class CursoUPTCompleto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Ciclo { get; set; }
        public double HT { get; set; }
        public double HP { get; set; }
        public double TH { get; set; }
        public double Creditos { get; set; }
        public string Prerequisito { get; set; }

        public string ConvertirALinea()
        {
            return Codigo + "|" +
                   Nombre + "|" +
                   Ciclo + "|" +
                   HT.ToString(CultureInfo.InvariantCulture) + "|" +
                   HP.ToString(CultureInfo.InvariantCulture) + "|" +
                   TH.ToString(CultureInfo.InvariantCulture) + "|" +
                   Creditos.ToString(CultureInfo.InvariantCulture) + "|" +
                   Prerequisito;
        }

        public static CursoUPTCompleto DesdeLinea(string linea)
        {
            string[] p = linea.Split('|');

            if (p.Length < 8)
                return null;

            return new CursoUPTCompleto
            {
                Codigo = p[0],
                Nombre = p[1],
                Ciclo = p[2],
                HT = double.Parse(p[3], CultureInfo.InvariantCulture),
                HP = double.Parse(p[4], CultureInfo.InvariantCulture),
                TH = double.Parse(p[5], CultureInfo.InvariantCulture),
                Creditos = double.Parse(p[6], CultureInfo.InvariantCulture),
                Prerequisito = p[7]
            };
        }
    }

    public static class ArchivoRegistro
    {
        private static string CarpetaData
        {
            get
            {
                return Path.Combine(Application.StartupPath, "Data");
            }
        }

        private static string ArchivoConvalidaciones
        {
            get
            {
                return Path.Combine(CarpetaData, "convalidaciones.txt");
            }
        }

        public static void GuardarConvalidaciones(List<ConvalidacionRegistro> lista)
        {
            if (!Directory.Exists(CarpetaData))
                Directory.CreateDirectory(CarpetaData);

            List<string> lineas = new List<string>();

            foreach (ConvalidacionRegistro c in lista)
            {
                lineas.Add(c.ConvertirALinea());
            }

            File.WriteAllLines(ArchivoConvalidaciones, lineas);
        }

        public static List<ConvalidacionRegistro> LeerConvalidaciones()
        {
            List<ConvalidacionRegistro> lista = new List<ConvalidacionRegistro>();

            if (!File.Exists(ArchivoConvalidaciones))
                return lista;

            string[] lineas = File.ReadAllLines(ArchivoConvalidaciones);

            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea))
                    continue;

                ConvalidacionRegistro c = ConvalidacionRegistro.DesdeLinea(linea);

                if (c != null)
                    lista.Add(c);
            }

            return lista;
        }

        public static List<CursoUPTRegistro> LeerCursosUPT()
        {
            return ArchivoCursosGestion.LeerCursosParaCombo();
        }
    }

    public static class ArchivoCursosGestion
    {
        private static string CarpetaData
        {
            get
            {
                return Path.Combine(Application.StartupPath, "Data");
            }
        }

        private static string RutaArchivoCursos
        {
            get
            {
                return Path.Combine(CarpetaData, "cursos_upt.txt");
            }
        }

        public static void GuardarCursos(List<CursoUPTCompleto> cursos)
        {
            if (!Directory.Exists(CarpetaData))
                Directory.CreateDirectory(CarpetaData);

            List<string> lineas = new List<string>();

            foreach (CursoUPTCompleto curso in cursos)
            {
                lineas.Add(curso.ConvertirALinea());
            }

            File.WriteAllLines(RutaArchivoCursos, lineas);
        }

        public static List<CursoUPTCompleto> LeerCursos()
        {
            List<CursoUPTCompleto> cursos = new List<CursoUPTCompleto>();

            if (!File.Exists(RutaArchivoCursos))
                return cursos;

            string[] lineas = File.ReadAllLines(RutaArchivoCursos);

            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea))
                    continue;

                CursoUPTCompleto curso = CursoUPTCompleto.DesdeLinea(linea);

                if (curso != null)
                    cursos.Add(curso);
            }

            return cursos;
        }

        public static List<CursoUPTRegistro> LeerCursosParaCombo()
        {
            List<CursoUPTRegistro> lista = new List<CursoUPTRegistro>();
            List<CursoUPTCompleto> cursos = LeerCursos();

            foreach (CursoUPTCompleto curso in cursos)
            {
                lista.Add(new CursoUPTRegistro
                {
                    Codigo = curso.Codigo,
                    Nombre = curso.Nombre,
                    Creditos = curso.Creditos
                });
            }

            return lista;
        }
    }
}
