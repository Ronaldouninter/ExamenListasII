using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas_genericas
{
    internal class Acciones
    {
        private List lista = new List();
        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public int Matricula { get; set; }
        public Acciones()
        {
            Carrera = "Ingeniería en sistemas";
            Nombre = "Diego";
            Matricula = 113406;
        }
        public Acciones(string carrera, string nombre, int matricula)
        {
            Carrera = carrera;
            Nombre = nombre;
            Matricula = matricula;
        }
        public void Agregar()
        {
            Console.WriteLine("Ingrese el número de nombres que desea agregar:");
            int n;
            if (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
                return;
            }
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Ingrese el nombre {i + 1}:");
                string nombres = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nombres))
                {
                    lista.Add(nombres);
                }
                else
                {
                    Console.WriteLine("Nombre inválido.");
                }
            }
        }
        public void Mostrar()
        {
            foreach (var i in lista)
            {
                Console.WriteLine(i);
            }
        }
        public void Eliminar(string i)
        {
            if (lista.Contains(i))
            {
                lista.Remove(i);
            }
            else
            {
                Console.WriteLine("El elemento no existe en la lista.");
            }
        }
        public void Buscar(string i)
        {
            if (lista.Contains(i))
            {
                Console.WriteLine(" existe en la lista.");
            }
            else
            {
                Console.WriteLine(" no existe en la lista.");
            }
        }
        public string Minimo()
        {
            return lista.Min();
        }
        public string Maximo()
        {
            return lista.Max();
        }
        public void OrdenarAscendente()
        {
            lista.Sort();
        }
        public void OrdenarDescendente()
        {
            lista.Sort();
            lista.Reverse();
        }
        public string Primero()
        {
            return lista.FirstOrDefault();
        }
        public void invertir()
        {
            lista.Reverse();
        }
        public void Limpiar()
        {
            lista.Clear();
        }
        public bool Actualizar(int indice, string nuevoNombre)
        {
            if (indice >= 0 && indice < lista.Count && !string.IsNullOrWhiteSpace(nuevoNombre))
            {
                lista[indice] = nuevoNombre;
                return true;
            }
            return false;
        }
        public void ConvertirAArreglo()
        {
            double[] arreglo = lista.ToArray();
            Console.WriteLine("Arreglo: ");
            foreach (var item in arreglo)
            {
                Console.WriteLine(item);
            }
        }
        public string ExportarExcel(string nombreArchivo)
        {
            try
            {
                using (var workbook = new ClosedXML.Excel.XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Lista");
                    for (int i = 0; i < lista.Count; i++)
                    {
                        worksheet.Cell(i + 1, 1).Value = lista[i];
                    }
                    workbook.SaveAs(nombreArchivo);
                }
                return "Archivo exportado exitosamente.";
            }
            catch (Exception ex)
            {
                return "Error al exportar el archivo: " + ex.Message;
            }
