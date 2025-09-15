using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenListasII
{

    internal class Program
    {
        public enum EnumMenu
        {
            Agregarnumero = 1, Mostrarlista, Actualizar, Eliminar, Min,Max, Primero,Ultimo, Ordenar,Mostraralreves
        }

        static void Main(string[] args)
        {
            List<string> nombres = new List<string>();
            Acciones acciones = new Acciones();
            List<double> listanombre = new List<double>();

            Console.WriteLine("Nombre: " + listanombre.Nombre);
            Console.WriteLine("Carrera: " + listanombre.Carrera);
            Console.WriteLine("Matricula: " + listanombre.Matricula);
            Console.WriteLine();

            while (true)
            {
                switch (Menu())
                {
                    case 1:
                        acciones.Agregarnúmero();
                        Console.WriteLine("Nombres agregados.");
                        break;

                    case 2: 
                        acciones.Mostrarlista();
                        break;

                    case 3:
                        Console.WriteLine("Nombre actualizado" + acciones.Actualizar);
                        break;

                    default:
                        break;
                }
            }
        }

        static EnumMenu Menu()
        {
            Console.WriteLine("Agregar");
            Console.WriteLine("Mostrarlista");
            Console.WriteLine("Actualizar");
            Console.WriteLine("Eliminar");
            Console.WriteLine("Min");
            Console.WriteLine("Max");
            Console.WriteLine("primero");
            Console.WriteLine("Ultimo");
            Console.WriteLine("Ordenar");
            Console.WriteLine("Mostrar al reves");
            Console.WriteLine("Convertir lista a arreglo y mostrar");
            Console.WriteLine("Exportar");
            EnumMenu opcion = (EnumMenu)Convert.ToInt32(Console.ReadLine());
            return opcion;
        }
    }
}
