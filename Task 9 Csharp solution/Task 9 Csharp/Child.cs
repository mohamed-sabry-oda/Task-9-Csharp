using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_9_Csharp
{
    internal class Child : Parent
    {
        public sealed override double SealedSalary { get; set; }

        public Child(int salary)
        {
            SealedSalary = salary;
        }
        public void DisplaySalary()
        {
            Console.WriteLine($"Salary is {SealedSalary}");
        }
    }
}
