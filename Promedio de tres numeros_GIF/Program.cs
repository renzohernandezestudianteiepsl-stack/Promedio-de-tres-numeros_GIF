using System;
using System.Activities.Expressions;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Promedio_de_tres_numeros_GIF
{
    class Program
    {
        private static object numero2;
        private static double numero3;

        public static string Promedio { get; private set; }
        public static object promedio { get; private set; }

        static void Main(string[] args, double numero1)
        {
            double numero1; numero2, numero3, promedio;
            Console.WriteLine(" Ingrese el primer numero ");
            numero1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine(" Ingrese el segundo numero ");
            numero2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine(" Ingrese el tercer numero ");
            numero3 = Convert.ToDouble(Console.ReadLine());
            Promedio = (numero1 + numero2 + numero3) / "3";
            Console .WriteLine writeLine ("El promedio de los tres numeros es: " + promedio) ;
            Console.WriteLine Readkey();

        }
    }




