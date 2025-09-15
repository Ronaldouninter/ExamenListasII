using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
namespace Listas_genericas
{
    internal class Acciones
    {
        private List<double> listanombre = new List<double>();

        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public string Matricula { get; set; }

        public Acciones()
        {
            Carrera = "Ingeniería en sistemas";
            Nombre = "Diego";
            Matricula = "113406";
        }

        public Acciones(string carrera, string nombre, string matricula)
        {
            Carrera = carrera;
            Nombre = nombre;
            Matricula = matricula;
        }

        public void Agregar()
        {
            Console.WriteLine("Ingrese la cantidad de números que desea agregar:");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
                return;
            }

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Ingrese el número {i + 1}: ");
                if (double.TryParse(Console.ReadLine(), out double numero))
                {
                    listanombre.Add(numero);
                }
                else
                {
                    Console.WriteLine("Número inválido.");
                }
            }
        }

        public void Mostrar()
        {
            Console.WriteLine("Elementos en la lista:");
            foreach (var i in listanombre)
            {
                Console.WriteLine(i);
            }
        }

        public void Eliminar(double v)
        {
            if (listanombre.Contains(v))
            {
                listanombre.Remove(v);
                Console.WriteLine($"Elemento {v} eliminado.");
            }
            else
            {
                Console.WriteLine("El elemento no existe en la lista.");
            }
        }

        public void Buscar(double v)
        {
            if (listanombre.Contains(v))
            {
                Console.WriteLine("El elemento existe en la lista.");
            }
            else
            {
                Console.WriteLine("El elemento no existe en la lista.");
            }
        }

        public double Minimo()
        {
            return listanombre.Min();
        }

        public double Maximo()
        {
            return listanombre.Max();
        }

        public void OrdenarAscendente()
        {
            listanombre.Sort();
        }

        public void OrdenarDescendente()
        {
            listanombre .Sort();
            listanombre.Reverse();
        }

        public double Primero()
        {
            return listanombre.FirstOrDefault();
        }

        public void Invertir()
        {
            listanombre.Reverse();
        }

        public void Limpiar()
        {
            listanombre.Clear();
        }

        public bool Actualizar(int indice, double nuevoValor)
        {
            if (indice >= 0 && indice < listanombre.Count)
            {
                listanombre[indice] = nuevoValor;
                return true;
            }
            return false;
        }

        public void ConvertirAArreglo()
        {
            double[] arreglo = listanombre.ToArray();
            Console.WriteLine("Contenido del arreglo:");
            foreach (var item in arreglo)
            {
                Console.WriteLine(item);
            }
        }

        public string ExportarExcel(string nombreArchivo)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Lista");
                    for (int i = 0; i < listanombre.Count; i++)
                    {
                        worksheet.Cell(i + 1, 1).Value = listanomre[i];
                    }
                    workbook.SaveAs(nombreArchivo);
                }
                return "Archivo exportado exitosamente.";
            }
            catch (Exception ex)
            {
                return "Error al exportar el archivo: " + ex.Message;
            }
        }
    }
}
