using System;

namespace Task_9_Csharp
{
    internal class Program
    {

        static void Main(string[] args)
        {
            #region Problem 4
            //Child child01 = new Child(9000);
            //child01.DisplaySalary();
            #endregion


            #region Problem 5
            //Utility.Perimeter(5,6);
            #endregion

            #region Problem 6
            // object initializer
            //ComplexNumber Complex01= new ComplexNumber() { Real = 2, Imag = 2};
            //Console.WriteLine(Complex01);
            //ComplexNumber Complex02 = new ComplexNumber() { Real=2, Imag=2};
            //Console.WriteLine(Complex02);
            //ComplexNumber Complex03 = default;
            //Complex03 = Complex01 * Complex02;
            //Console.WriteLine(Complex03);
            #endregion


            #region Problem 7
            //Utility.CToF(25);
            #endregion


            #region Problem 8
            //Employee[] employees = { new Employee(1,"mohamed"),
            //    new Employee(2,"mahmoud"),
            //    new Employee(3,"Sabry")
            //};

            //Employee employee01 = new Employee(2, "mahmoud");

            //Console.WriteLine(Helper2<Employee>.SearchArray(employees,employee01));
            #endregion


            #region Problem 9
            //Console.WriteLine(Helper2<int>.Max(7, 6));//7
            //Console.WriteLine(Helper2<double>.Max(5.5,4));//5.5
            //Console.WriteLine(Helper2<string>.Max("mohamed","ahmed"));//mohamed
            #endregion


            #region Problem 10
            //int[] numbers = { 1, 2, 3, 2, 4 };
            //Helper2<int>.ReplaceArray(numbers,2,99);
            //Console.WriteLine(string.Join(" ",numbers));
            #endregion


            #region Problem 11
            //Rectangle rectangle01 = new Rectangle{ Width = 5, Length = 3 };
            //Rectangle rectangle02 = new Rectangle { Width = 8, Length = 4 };
            //Rectangle.Swap(ref rectangle02, ref rectangle01);
            //Console.WriteLine("after swap");
            //Console.WriteLine(rectangle01);
            //Console.WriteLine(rectangle02);
            #endregion



            #region Problem 12
            //Department Dept01 = new Department{ Id = 1, Name = "IT"};
            //Department Dept02 = new Department{ Id = 2, Name = "HR" };

            //Employee[] employees =
            //{
            //    new Employee{Id = 1, Name = "mohamed" , Dept = Dept01},
            //    new Employee{Id = 2, Name = "sabry" , Dept = Dept02}
            //};

            //Employee searchTarget = new Employee { Id = 2, Name = "sabry", Dept = Dept02 };

            //Console.WriteLine(Helper2<Employee>.SearchArray(employees,searchTarget));
            #endregion



            #region Problem 13
            // ---- Struct Example ----
            //CircleStruct s1 = new CircleStruct { Radius = 5, Color = "Red" };
            //CircleStruct s2 = new CircleStruct { Radius = 5, Color = "Red" };

            //Console.WriteLine("Struct comparisons:");
            //Console.WriteLine($"s1 == s2: {s1 == s2}");
            //Console.WriteLine($"s1.Equals(s2): {s1.Equals(s2)}");

            //// ---- Class Example ----
            //CircleClass c1 = new CircleClass { Radius = 5, Color = "Red" };
            //CircleClass c2 = new CircleClass { Radius = 5, Color = "Red" };

            //Console.WriteLine("\nClass comparisons:");
            //Console.WriteLine($"c1 == c2: {c1 == c2}");
            //Console.WriteLine($"c1.Equals(c2): {c1.Equals(c2)}");
            #endregion
        }
    }
}
