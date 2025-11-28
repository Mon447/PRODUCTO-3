using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace PRODUCTO_3
{

    public partial class Form1 : Form
    {
        private ArbolBinarioBusqueda abbEstudiantes;
        // Lista auxiliar para operaciones de conjuntos y LINQ
        private List<Estudiante> todosLosEstudiantes;

        public Form1()
        {
            InitializeComponent();
            abbEstudiantes = new ArbolBinarioBusqueda();
            todosLosEstudiantes = new List<Estudiante>();

            // Carga inicial de datos al abrir la ventana
            CargarDatosIniciales();
        }

        private void CargarDatosIniciales()
        {

            var e1 = new Estudiante(405, "Jimena Hernández");
            var e2 = new Estudiante(2404, "Angel Tirzo");
            var e3 = new Estudiante(625, "Cristina Tirzo");
            var e4 = new Estudiante(758, "Mateo Dharius");
            var e5 = new Estudiante(124, "Alisson Aixa");

            // Insertar en el ABB
            abbEstudiantes.Insertar(e1);
            abbEstudiantes.Insertar(e2);
            abbEstudiantes.Insertar(e3);
            abbEstudiantes.Insertar(e4);
            abbEstudiantes.Insertar(e5);

            // Añadir a la lista global
            todosLosEstudiantes.AddRange(new Estudiante[] { e1, e2, e3, e4, e5 });

            // Asignar Materias (Diccionario)
            e1.Materias.Add("FÍSICA", new Materia("FÍSICA", 8.8));
            e1.Materias.Add("PROGRAMACIÓN", new Materia("PROGRAMACIÓN", 10.0));
            e1.Materias.Add("MATEMÁTICAS", new Materia("MATEMÁTICAS", 9.5));

            e2.Materias.Add("QUÍMICA", new Materia("QUÍMICA", 9.0));
            e2.Materias.Add("MATEMÁTICAS", new Materia("MATEMÁTICAS", 7.0));

            // ... (Añadir las demás materias de e3, e4, e5 si es necesario)

            // Asignación de Actividades (Conjuntos)
            e1.ActividadesExtracurriculares.Add("FUTBOL");
            e1.ActividadesExtracurriculares.Add("ROBOTICA");
            e1.ActividadesExtracurriculares.Add("DANZA");

            e2.ActividadesExtracurriculares.Add("FUTBOL");
            e2.ActividadesExtracurriculares.Add("MÚSICA");

            e4.ActividadesExtracurriculares.Add("FUTBOL");
            e4.ActividadesExtracurriculares.Add("ROBOTICA");

            listOutput.Items.Add("DATOS INICIALES CARGADOS.");
            listOutput.Items.Add($"TOTAL DE ESTUDIANTES: {todosLosEstudiantes.Count}");
        }
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtMatricula.Text, out int matricula) && !string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                // 1. Verificar si ya existe 
                if (abbEstudiantes.Buscar(matricula) != null)
                {
                    MessageBox.Show("LA MATRICULA YA EXISTE", "MATRICULA DUPLICADA.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Crear y preparar el nuevo estudiante
                var nuevoEstudiante = new Estudiante(matricula, txtNombre.Text);

                // 3. Integrar a las estructuras
                abbEstudiantes.Insertar(nuevoEstudiante);
                todosLosEstudiantes.Add(nuevoEstudiante);

                listOutput.Items.Clear();
                listOutput.Items.Add($"ESTUDIANTE {txtNombre.Text} MATRICULA {matricula} INSERTADO CORRECTAMENTE.");

                // Limpiar campos
                txtMatricula.Clear();
                txtNombre.Clear();
            }
            else
            {
                MessageBox.Show("INGRESE UNA MATRICULA Y UN NOMBRE", "ERROR DE ENTRADA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtMatricula.Text, out int matricula))
            {
                Estudiante encontrado = abbEstudiantes.Buscar(matricula);
                listOutput.Items.Clear();

                if (encontrado != null)
                {
                    listOutput.Items.Add($"ESTUDIANTE ENCONTRADO");
                    listOutput.Items.Add($"NOMBRE: {encontrado.Nombre}");
                    listOutput.Items.Add($"MATRICULA: {encontrado.Matricula}");
                    listOutput.Items.Add($"PROMEDIO ACTUAL: {encontrado.ConsultarPromedio():F2}");

                    // Mostrar materias (Diccionario)
                    listOutput.Items.Add("MATERIAS");
                    if (encontrado.Materias.Count == 0)
                    {
                        listOutput.Items.Add("NO TIENE MATERIAS ASIGNADAS.");
                    }
                    else
                    {
                        foreach (var materia in encontrado.Materias.Values)
                        {
                            listOutput.Items.Add($"- {materia.Nombre}: {materia.Calificacion}");
                        }
                    }
                }
                else
                {
                    listOutput.Items.Add($"ERROR NO SE ENCONTRO NINGUN ESTUDIANTE CON ESA MATRICULA. {matricula}.");
                }
            }
            else
            {
                MessageBox.Show("INGRESE UNA MATRICULA VALIDA.", "ERROR DE ENTRADA.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPromedio_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtMatricula.Text, out int matricula))
            {
                Estudiante encontrado = abbEstudiantes.Buscar(matricula);
                listOutput.Items.Clear();

                if (encontrado != null)
                {
                    double promedio = encontrado.ConsultarPromedio();
                    listOutput.Items.Add($"PROMEDIO DE {encontrado.Nombre}: {promedio:F2}");
                }
                else
                {
                    listOutput.Items.Add($"ESTUDIANTE NO ENCONTRADO.");
                }
            }
            else
            {
                MessageBox.Show("INGRESE UNA MATRICULA VALIDA", "ERROR DE ENTRADA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnInorden_Click(object sender, EventArgs e)
        {
            listOutput.Items.Clear();
            listOutput.Items.Add("LISTADO DE ESTUDIANTES ORDENADO (INORDEN POR MATRICULA)");

            // Se utiliza la lista global y LINQ para obtener el orden por matrícula, 
            // simulando el recorrido Inorden del ABB.
            var listaOrdenada = todosLosEstudiantes.OrderBy(s => s.Matricula).ToList();

            foreach (var est in listaOrdenada)
            {
                listOutput.Items.Add(est.ToString());
            }
        }

        private void btnInterseccion_Click(object sender, EventArgs e)
        {
            listOutput.Items.Clear();


            // 1. Obtener los conjuntos base (usando 's' para evitar el error CS0136)
            HashSet<Estudiante> inscritosFutbol = new HashSet<Estudiante>(
        todosLosEstudiantes.Where(s => s.ActividadesExtracurriculares.Contains("FUTBOL"))
      );
            HashSet<Estudiante> inscritosRobotica = new HashSet<Estudiante>(
              todosLosEstudiantes.Where(s => s.ActividadesExtracurriculares.Contains("ROBOTICA"))
            );

            // 2. Aplicar la Intersección
            inscritosFutbol.IntersectWith(inscritosRobotica);

            if (inscritosFutbol.Count > 0)
            {
                listOutput.Items.Add("ESTUDIANTES QUE ESTAN EN FUTBOL Y ROBOTICA:");
                foreach (var est in inscritosFutbol)
                {
                    listOutput.Items.Add($"- {est.Nombre}");
                }
            }
            else
            {
                listOutput.Items.Add("NINGUN ESTUDIANTE COMPARTE ACTIVIDADES.");
            }

            // 3. Diferencia (Solo FUTBOL, NO ROBOTICA)
            var soloFutbol = new HashSet<Estudiante>(
        todosLosEstudiantes.Where(s => s.ActividadesExtracurriculares.Contains("FUTBOL"))
      );
            soloFutbol.ExceptWith(inscritosRobotica);

            listOutput.Items.Add("ESTUDIANTES QUE SOLO ESTÁN EN FUTBOL:");
            if (soloFutbol.Count > 0)
            {
                foreach (var est in soloFutbol)
                {
                    listOutput.Items.Add($"- {est.Nombre}");
                }
            }
            else
            {
                listOutput.Items.Add("NINGUN ESTUDIANTE ESTA SOLO EN FUTBOL.");
            }
        }
    }
}
 