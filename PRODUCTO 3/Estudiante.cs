using PRODUCTO_3;
using System;
using System.Collections.Generic;
using System.Linq; 

public class Estudiante
{
    public int Matricula { get; set; }
    public string Nombre { get; set; }

    // Diccionario para Materias y Calificaciones
    public Dictionary<string, Materia> Materias { get; private set; }

    // Conjunto para Actividades Extracurriculares
    public HashSet<string> ActividadesExtracurriculares { get; private set; }

    // Propiedades del Nodo ABB
    public Estudiante Izquierda { get; set; }
    public Estudiante Derecha { get; set; }

    public Estudiante(int matricula, string nombre)
    {
        Matricula = matricula;
        Nombre = nombre;
        Materias = new Dictionary<string, Materia>();
        ActividadesExtracurriculares = new HashSet<string>();
        Izquierda = null;
        Derecha = null;
    }

    // Método para calcular el promedio
    public double ConsultarPromedio()
    {
        if (Materias.Count == 0)
        {
            return 0.0;
        }
        // Utiliza LINQ para calcular el promedio de las calificaciones
        return Materias.Values.Average(m => m.Calificacion);
    }

    public override string ToString()
    {
        return $"[MATRICULA: {Matricula}, NOMBRE: {Nombre}, PROMEDIO: {ConsultarPromedio():F2}]";
    }


    // Sobrescribe Equals para definir que dos estudiantes son iguales si tienen la misma Matricula
    public override bool Equals(object obj)
    {
        return Equals(obj as Estudiante);
    }

    public bool Equals(Estudiante otro)
    {
        if (otro is null) return false;
        if (ReferenceEquals(this, otro)) return true;

        // La comparación se realiza ÚNICAMENTE por la Matricula
        return Matricula == otro.Matricula;
    }

    // Sobrescribe GetHashCode para que el HashSet pueda indexar y buscar objetos eficientemente
    public override int GetHashCode()
    {
        return Matricula.GetHashCode();
    }
}
