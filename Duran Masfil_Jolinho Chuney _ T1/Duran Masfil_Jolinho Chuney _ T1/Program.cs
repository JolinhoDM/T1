using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duran_Masfil_Jolinho_Chuney___T1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("Escoge Una Opción:");
                Console.WriteLine("Registrar Alumno (1)");
                Console.WriteLine("Mostrar Estudiantes (2)");
                Console.WriteLine("Buscar Alumno por ID (3)");
                Console.WriteLine("Reporte de Notas (4)");

                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1: Menu.Registrate(); break;
                    case 2: Menu.Mostrar(); break;
                    case 3: Menu.Buscar(); break;
                    case 4: Menu.Reporte(); break;
                }
            }
            while (opcion != 5);

            

        }
    }
}
