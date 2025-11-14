using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArregloLib;

namespace ProyectoPrincipal
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de números del arreglo: ");
            int n = int.Parse(Console.ReadLine());

            Arreglo miArreglo = new Arreglo(n);

            bool salir = false;
            while (!salir)
            {
                Console.Clear();

                Console.WriteLine("----- Menú -----");
                Console.WriteLine("1. Mostrar todos los elementos");
                Console.WriteLine("2. Mostrar elementos elevados a una potencia");
                Console.WriteLine("3. Modificar un valor en el arreglo");
                Console.WriteLine("4. Mostrar elementos en orden descendente");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                int opcion = int.Parse(Console.ReadLine());

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        miArreglo.Mostrar();
                        break;
                    case 2:
                        Console.Write("Ingrese la potencia: ");
                        int potencia = int.Parse(Console.ReadLine());
                        miArreglo.MostrarPotencia(potencia);
                        break;
                    case 3:
                        Console.Write("Ingrese la posición a modificar (0 a {0}): ", n - 1);
                        int pos = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese el nuevo valor: ");
                        int valor = int.Parse(Console.ReadLine());
                        miArreglo.Modificar(pos, valor);
                        break;
                    case 4:
                        miArreglo.MostrarDescendente();
                        break;
                    case 5:
                        salir = true;
                        continue;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }
    }
}
