using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_9_Csharp
{
    internal struct Rectangle
    {
        public int Length { get; set; }
        public int Width { get; set; }

        public override string ToString()
        {
            return $"Length {Length} Width {Width}";
        }

        public static void Swap(ref Rectangle r1, ref Rectangle r2)
        {
            Rectangle temp = r1;
            r1 = r2;
            r2 = temp;
        }
    }
}
