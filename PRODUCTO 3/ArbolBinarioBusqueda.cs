using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRODUCTO_3
{
    public class ArbolBinarioBusqueda
    {
        private Estudiante Raiz { get; set; }

        public ArbolBinarioBusqueda()
        {
            Raiz = null;
        }


        // 1. Insertar Estudiante ordenado por matricula
        public void Insertar(Estudiante nuevoEstudiante)
        {
            Raiz = InsertarRecursivo(Raiz, nuevoEstudiante);
        }

        private Estudiante InsertarRecursivo(Estudiante nodoActual, Estudiante nuevoEstudiante)
        {
            if (nodoActual == null)
            {
                return nuevoEstudiante;
            }

            // Si la nueva matrícula es menor, ir a la izquierda
            if (nuevoEstudiante.Matricula < nodoActual.Matricula)
            {
                nodoActual.Izquierda = InsertarRecursivo(nodoActual.Izquierda, nuevoEstudiante);
            }
            // Si la nueva matrícula es mayor, ir a la derecha
            else if (nuevoEstudiante.Matricula > nodoActual.Matricula)
            {
                nodoActual.Derecha = InsertarRecursivo(nodoActual.Derecha, nuevoEstudiante);
            }
            // Si son iguales, no se inserta (se asume matrícula única)

            return nodoActual;
        }
        

        // 2. Buscar estudiante por matrícula
        public Estudiante Buscar(int matricula)
        {
            return BuscarRecursivo(Raiz, matricula);
        }

        private Estudiante BuscarRecursivo(Estudiante nodoActual, int matricula)
        {
            if (nodoActual == null || nodoActual.Matricula == matricula)
            {
                return nodoActual;
            }

            if (matricula < nodoActual.Matricula)
            {
                return BuscarRecursivo(nodoActual.Izquierda, matricula);
            }
            else
            {
                return BuscarRecursivo(nodoActual.Derecha, matricula);
            }
        }

        // 3. Recorridos del Árbol (Mostrar Listado Ordenado = Inorden)
        // Produce un listado ordenado de estudiantes por matrícula.
        public void RecorrerInorden()
        {
            Console.WriteLine("\n--- Recorrido Inorden (Listado Ordenado por Matrícula) ---");
            RecorrerInordenRecursivo(Raiz);
        }

        private void RecorrerInordenRecursivo(Estudiante nodoActual)
        {
            if (nodoActual != null)
            {
                RecorrerInordenRecursivo(nodoActual.Izquierda);
                Console.WriteLine(nodoActual); // Procesa la Raíz
                RecorrerInordenRecursivo(nodoActual.Derecha);
            }
        }

        // Recorrido Preorden (Raíz -> Izquierda -> Derecha)
        public void RecorrerPreorden()
        {
            Console.WriteLine("\n--- Recorrido Preorden ---");
            RecorrerPreordenRecursivo(Raiz);
        }

        private void RecorrerPreordenRecursivo(Estudiante nodoActual)
        {
            if (nodoActual != null)
            {
                Console.WriteLine(nodoActual); // Procesa la Raíz
                RecorrerPreordenRecursivo(nodoActual.Izquierda);
                RecorrerPreordenRecursivo(nodoActual.Derecha);
            }
        }

        // Recorrido Postorden (Izquierda -> Derecha -> Raíz)
        public void RecorrerPostorden()
        {
            Console.WriteLine("\n--- Recorrido Postorden ---");
            RecorrerPostordenRecursivo(Raiz);
        }

        private void RecorrerPostordenRecursivo(Estudiante nodoActual)
        {
            if (nodoActual != null)
            {
                RecorrerPostordenRecursivo(nodoActual.Izquierda);
                RecorrerPostordenRecursivo(nodoActual.Derecha);
                Console.WriteLine(nodoActual); // Procesa la Raíz
            }
        }
    }
}
