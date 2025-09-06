using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_9_Csharp
{
    internal struct CircleStruct
    {
        public int Radius { get; set; }

        public string Color { get; set; }


        public override bool Equals(object obj)
        {
            if (obj is CircleStruct other)
                return this.Radius == other.Radius && this.Color == other.Color;
            return false;
        }

        public override int GetHashCode()
        {
            return (Radius, Color).GetHashCode();
        }

        public static bool operator ==(CircleStruct a, CircleStruct b)
        {
            return a.Equals(b);
        }

        public static bool operator !=(CircleStruct a, CircleStruct b)
        {
            return !a.Equals(b);
        }
    }
}
