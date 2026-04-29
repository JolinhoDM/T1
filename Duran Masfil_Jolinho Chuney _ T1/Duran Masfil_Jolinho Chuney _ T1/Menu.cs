using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duran_Masfil_Jolinho_Chuney___T1
{
    internal class Menu
    {
        public static Nodo cabezon = null;

        public static void Registrate()

        {
            Nodo nuevo = new Nodo();
            Console.WriteLine($"\n Ingresa tus nombres y apellidos: ");
            nuevo.Nombres = Console.ReadLine();

            Console.WriteLine($"\nIngresa tu edad: ");
            nuevo.edad = int.Parse(Console.ReadLine());
            nuevo.Codigo = "N" + (100, 200) + "P";

            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine($"\nNombre del curso {i + 1}: ");
                nuevo.notas[i, 0] = Console.ReadLine();
                Console.WriteLine("");

                int valor1 = -1;
                while (valor1 < 0 || valor1 > 20)
                {
                    Console.Write("Nota 1 (0-20): ");
                    string entrada = Console.ReadLine();
                    valor1 = int.Parse(entrada);

                    if (valor1 >= 0 && valor1 <= 20)
                    {
                        nuevo.notas[i, 1] = entrada;
                    }
                    else
                    {
                        Console.WriteLine("¡Error! La nota debe estar entre 0 y 20.");
                    }
                }

                int valor2 = -1;
                while (valor2 < 0 || valor2 > 20)
                {
                    Console.Write("Nota 2 (0-20): ");
                    string entrada = Console.ReadLine();
                    valor2 = int.Parse(entrada);

                    if (valor2 >= 0 && valor2 <= 20)
                    {
                        nuevo.notas[i, 2] = entrada;
                    }
                    else
                    {
                        Console.WriteLine("Nota no válida");
                    }
                }
                if (cabezon == null)
                {
                    cabezon = nuevo;
                }
                else
                {
                    Nodo temp = cabezon;
                    while (temp.siguiente != null)
                    {
                        temp = temp.siguiente;
                    }
                    temp.siguiente = nuevo;
                }
                Console.WriteLine("Resgistrado");

            }
            Console.WriteLine();
            Console.WriteLine("Resgistro de Alumno completado");
            Console.WriteLine();
            Console.WriteLine();
        }
        public static void Mostrar()
        {
            Nodo temp = cabezon;
            while (temp != null)
            {
                Console.WriteLine($"  Codigo:              {temp.Codigo}");
                Console.WriteLine($"  Nombres y Apellidos: {temp.Nombres}");
                Console.WriteLine($"  Edad:                {temp.edad}");
                Console.WriteLine();
                Console.WriteLine("Cursos               Nota 1        Nota 2");
                for (int i = 0; i < 2; i++)
                {
                    Console.WriteLine($"{temp.notas[i, 0],-20}\t{temp.notas[i, 1],-8}\t{temp.notas[i, 2],-8}");
                }
                temp = temp.siguiente;
            }
        }
        public static void Buscar()
        {

           
        }
        public static void Reporte()
        {

        }
    }
}
