using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AreaRectangulo_Peña
{
    class Program
    {
        static void Main(string[] args)
        {
            int Base, Altura, Area;
            Console.WriteLine("Ingrese su base y su altura porfavor: ");
            Base = int.Parse(Console.ReadLine());
            Altura = int.Parse(Console.ReadLine());

            Area = Base * Altura;

            Console.WriteLine("El area de este rectangulo es: " + Area);

        }
    }
}
