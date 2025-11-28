using PRODUCTO_3;
using System;
using System.Linq;
using System.Collections.Generic;

public class Programa
{
    public static void Main(string[] args)
    {

        ArbolBinarioBusqueda abbEstudiantes = new ArbolBinarioBusqueda();
        var todosLosEstudiantes = new List<Estudiante>();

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

        // Añadir a la lista global para operaciones de conjuntos
        todosLosEstudiantes.AddRange(new Estudiante[] { e1, e2, e3, e4, e5 });

        // Asignar Materias (Diccionario)
        e1.Materias.Add("FÍSICA", new Materia("FÍSICA", 8.0));
        e1.Materias.Add("PROGRAMACIÓN", new Materia("PROGRAMACIÓN", 10.0));
        e1.Materias.Add("MATEMÁTICAS", new Materia("MATEMÁTICAS", 9.5));

        e2.Materias.Add("QUÍMICA", new Materia("QUÍMICA", 9.0));
        e2.Materias.Add("MATEMÁTICAS", new Materia("MATEMÁTICAS", 7.0));

        e3.Materias.Add("DISEÑO", new Materia("DISEÑO", 10.0));
        e3.Materias.Add("HISTORIA", new Materia("HISTORIA", 8.5));

        e4.Materias.Add("DEPORTES", new Materia("DEPORTES", 6.0));
        e4.Materias.Add("PROGRAMACIÓN", new Materia("PROGRAMACIÓN", 8.5));

        e5.Materias.Add("FÍSICA", new Materia("FÍSICA", 7.5));
        e5.Materias.Add("CÁLCULO", new Materia("CÁLCULO", 9.0));

        // Corrección de la lógica de modificación (la clave debe coincidir con el Add)
        if (e1.Materias.ContainsKey("FÍSICA"))
        {
            e1.Materias["FÍSICA"].Calificacion = 8.8;
            Console.WriteLine("CALIFICACION DE JIMENA (FÍSICA) MODIFICADA A: 8.8");
        }

        // Asignación de Actividades (Conjuntos)
        e1.ActividadesExtracurriculares.Add("FUTBOL");
        e1.ActividadesExtracurriculares.Add("ROBOTICA");
        e1.ActividadesExtracurriculares.Add("DANZA");

        e2.ActividadesExtracurriculares.Add("FUTBOL");
        e2.ActividadesExtracurriculares.Add("MÚSICA");

        e3.ActividadesExtracurriculares.Add("ROBOTICA");
        e3.ActividadesExtracurriculares.Add("DANZA");

        e4.ActividadesExtracurriculares.Add("FUTBOL");
        e4.ActividadesExtracurriculares.Add("ROBOTICA");

        // Llamada a la función para permitir que el usuario añada más estudiantes
        IngresarEstudiantes(abbEstudiantes, todosLosEstudiantes);


        // Recorridos ABB
        abbEstudiantes.RecorrerInorden();
        abbEstudiantes.RecorrerPreorden();
        abbEstudiantes.RecorrerPostorden();

        // Promedios
        Console.WriteLine($"\nPROMEDIO DE {e1.Nombre} ({e1.Matricula}): {e1.ConsultarPromedio():F2}");
        Console.WriteLine($"PROMEDIO DE {e2.Nombre} ({e2.Matricula}): {e2.ConsultarPromedio():F2}");

        // Búsqueda
        Estudiante estudianteBuscado = abbEstudiantes.Buscar(758);
        if (estudianteBuscado != null)
        {
            Console.WriteLine($"\nESTUDIANTE ENCONTRADO CON MATRICULA 758: {estudianteBuscado.Nombre}");
        }

        // Operaciones de Conjuntos

        // Se crean los conjuntos base, incluyendo los datos del usuario.
        HashSet<Estudiante> inscritosFutbol = new HashSet<Estudiante>(
            todosLosEstudiantes.Where(s => s.ActividadesExtracurriculares.Contains("FUTBOL"))
        );
        HashSet<Estudiante> inscritosRobotica = new HashSet<Estudiante>(
            todosLosEstudiantes.Where(s => s.ActividadesExtracurriculares.Contains("ROBOTICA"))
        );

        // Intersección (FUTBOL Y ROBOTICA)
        inscritosFutbol.IntersectWith(inscritosRobotica);

        Console.WriteLine("\nESTUDIANTES QUE ESTAN EN FUTBOL Y ROBOTICA:");
        foreach (var est in inscritosFutbol)
        {
            Console.WriteLine($"- {est.Nombre}");
        }

        // Se crea un nuevo conjunto con todos los de FUTBOL para la operación ExceptWith
        var soloFutbol = new HashSet<Estudiante>(
            todosLosEstudiantes.Where(s => s.ActividadesExtracurriculares.Contains("FUTBOL"))
        );
        soloFutbol.ExceptWith(inscritosRobotica);

        Console.WriteLine("\nESTUDIANTES QUE SOLO ESTAN EN FUTBOL:");
        foreach (var est in soloFutbol)
        {
            Console.WriteLine($"- {est.Nombre}");
        }
        Console.ReadLine();
    }

    private static void IngresarEstudiantes(ArbolBinarioBusqueda abb, List<Estudiante> listaGlobal)
    {
        Console.WriteLine("\n--- MODO DE INGRESO DE NUEVOS ESTUDIANTES ---");
        bool ingresarMas = true;

        while (ingresarMas)
        {
            Console.Write("¿DESEA INGRESAR UN NUEVO ESTUDIANTE? (ESCRIBA 'S' PARA SI, 'N' PARA NO): ");

            string respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (respuesta == "S")
            {
                int matricula;
                string nombre;

                // 1. Pedir Matrícula 
                Console.Write("INGRESE LA MATRICULA: ");

                if (!int.TryParse(Console.ReadLine() ?? "", out matricula))
                {
                    Console.WriteLine("MATRICULA INVALIDA.");
                    continue;
                }

                // 2. Pedir Nombre
                Console.Write("INGRESE EL NOMBRE COMPLETO: ");

                nombre = (Console.ReadLine() ?? "").Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.WriteLine("EL NOMBRE NO PUEDE ESTAR VACÍO.");
                    continue;
                }

                // 3. Pedir Actividades
                Console.Write("INGRESE LAS ACTIVIDADES EXTRACURRICULARES (SEPARE CON COMAS): ");

                string actividadesInput = Console.ReadLine() ?? "";

                // Crear y preparar el nuevo estudiante
                var nuevoEstudiante = new Estudiante(matricula, nombre);

                // Agregar Actividades al HashSet
                actividadesInput
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(a => a.Trim().ToUpper())
                    .ToList()
                    .ForEach(a => nuevoEstudiante.ActividadesExtracurriculares.Add(a));

                abb.Insertar(nuevoEstudiante);
                listaGlobal.Add(nuevoEstudiante);

                Console.WriteLine($"\nESTUDIANTE {nombre} (MATRICULA {matricula}) AGREGADO CON ÉXITO.\n");
            }
            else
            {
                ingresarMas = false;
                Console.WriteLine("\n--- FIN DEL INGRESO. PROCESANDO DATOS ---\n");
            }
        }
    }
}
