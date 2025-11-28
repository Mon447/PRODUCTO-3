using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRODUCTO_3
{
    public class Materia
    {
        public string Nombre { get; set; }
        public double Calificacion { get; set; }

        public Materia(string nombre, double calificacion)
        {
            Nombre = nombre;
            Calificacion = calificacion;
        }

        public override string ToString()
        {
            return $"{Nombre}: {Calificacion}";
        }
    }
}
