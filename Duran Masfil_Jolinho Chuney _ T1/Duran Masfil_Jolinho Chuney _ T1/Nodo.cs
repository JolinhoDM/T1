using Duran_Masfil_Jolinho_Chuney___T1;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duran_Masfil_Jolinho_Chuney___T1
{
    internal class Nodo
    {
         public string Codigo { get; set; }
        public string Nombres { get; set; }

        public int edad { get; set; }

        public string correo { get; set; }

        public string[,] notas { get; set; } = new string[2, 3];

        public Nodo siguiente { get; set; }
    }
}
