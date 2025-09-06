using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_9_Csharp
{
    internal class Utility
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public static void Perimeter(int Width, int Height)
        {
            Console.WriteLine($"Perimeter is {(Width + Height) * 2}");
        }


        public static void CToF(int temp)
        {
            Console.WriteLine($"temperatures Celsius is {temp}\ntemperatures Fahrenheit{(temp * 1.8) + 32}");
        }
    }
}
