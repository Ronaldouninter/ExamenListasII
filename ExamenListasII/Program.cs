using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excl;

namespace Listas_genericas
{
    public enum MenuOpciones
    {
        Agregar = 1,
        Mostrar,
        Actualizar,
        Eliminar,
        Minimo,
        Primero,
        Maximo,
        OrdenarAscendente,
        OrdenarDescendente,
        Invertir,
        ConvertirArreglo,
        ExportarExcel,
        Salir
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acc = new Acciones();

            Console.WriteLine("Nombre: " + acc.Nombre);
            Console.WriteLine("Carrera: " + acc.Carrera);
            Console.WriteLine("Matrícula: " + acc.Matricula);
            Console.WriteLine();

            while (true)
            {
                MenuOpciones opcion = MostrarMenu();

                switch (opcion)
                {
                    case MenuOpciones.Agregar:
                        acc.Agregar();
                        Console.WriteLine("Números agregados correctamente.");
                        break;

                    case MenuOpciones.Mostrar:
                        acc.Mostrar();
                        break;

                    case MenuOpciones.Actualizar:
                        Console.Write("Ingrese el índice a actualizar: ");
                        if (int.TryParse(Console.ReadLine(), out int indiceActualizar))
                        {
                            Console.Write("Ingrese el nuevo valor (double): ");
                            if (double.TryParse(Console.ReadLine(), out double nuevoValor))
                            {
                                if (acc.Actualizar(indiceActualizar, nuevoValor))
                                    Console.WriteLine("Valor actualizado.");
                                else
                                    Console.WriteLine("Índice inválido.");
                            }
                            else
                            {
                                Console.WriteLine("Valor inválido.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Índice inválido.");
                        }
                        break;

                    case MenuOpciones.Eliminar:
                        Console.Write("Ingrese el número a eliminar: ");
                        if (double.TryParse(Console.ReadLine(), out double valorEliminar))
                        {
                            acc.Eliminar(valorEliminar);
                        }
                        else
                        {
                            Console.WriteLine("Número inválido.");
                        }
                        break;

                    case MenuOpciones.Minimo:
                        Console.WriteLine("El mínimo es: " + acc.Minimo());
                        break;

                    case MenuOpciones.Primero:
                        Console.WriteLine("El primer valor es: " + acc.Primero());
                        break;

                    case MenuOpciones.Maximo:
                        Console.WriteLine("El máximo es: " + acc.Maximo());
                        break;

                    case MenuOpciones.OrdenarAscendente:
                        acc.OrdenarAscendente();
                        Console.WriteLine("Lista ordenada en forma ascendente.");
                        break;

                    case MenuOpciones.OrdenarDescendente:
                        acc.OrdenarDescendente();
                        Console.WriteLine("Lista ordenada en forma descendente.");
                        break;

                    case MenuOpciones.Invertir:
                        acc.Invertir();
                        Console.WriteLine("Lista invertida.");
                        break;

                    case MenuOpciones.ConvertirArreglo:
                        acc.ConvertirAArreglo();
                        break;

                    case MenuOpciones.ExportarExcel:
                        Console.Write("Ingrese la ruta del archivo para exportar (ej. C:\\ruta\\archivo.xlsx): ");
                        string ruta = Console.ReadLine();
                        string resultado = acc.ExportarExcel(ruta);
                        Console.WriteLine(resultado);
                        break;

                    case MenuOpciones.Salir:
                        Console.WriteLine("Saliendo del programa...");
                        return;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static MenuOpciones MostrarMenu()
        {
            Console.WriteLine("-------- Menú --------");
            Console.WriteLine("1. Agregar número");
            Console.WriteLine("2. Mostrar lista");
            Console.WriteLine("3. Actualizar valor");
            Console.WriteLine("4. Eliminar número");
            Console.WriteLine("5. Mostrar mínimo");
            Console.WriteLine("6. Mostrar primer valor");
            Console.WriteLine("7. Mostrar máximo");
            Console.WriteLine("8. Ordenar ascendente");
            Console.WriteLine("9. Ordenar descendente");
            Console.WriteLine("10. Invertir lista");
            Console.WriteLine("11. Convertir lista a arreglo");
            Console.WriteLine("12. Exportar a Excel");
            Console.WriteLine("13. Salir");
            Console.WriteLine("----------------------");
            Console.Write("Seleccione una opción: ");

            if (int.TryParse(Console.ReadLine(), out int opcion) &&
                Enum.IsDefined(typeof(MenuOpciones), opcion))
            {
                return (MenuOpciones)opcion;
            }

            Console.WriteLine("Entrada inválida. Seleccionando opción predeterminada: Mostrar.");
            return MenuOpciones.Mostrar;
        }
    }
}