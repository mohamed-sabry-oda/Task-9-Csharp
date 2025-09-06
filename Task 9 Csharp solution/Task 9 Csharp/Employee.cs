using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_9_Csharp
{
    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Department Dept { get; set; }

        // Override Equals
        //public override bool Equals(object obj)
        //{
        //    if (obj == null || GetType() != obj.GetType())
        //        return false;

        //    Employee other = (Employee)obj;
        //    return this.Id == other.Id && this.Name == other.Name;
        //}


        #region Problem 12
        public override bool Equals(object obj)
        {
            if (obj is Employee other)
                return this.Id == other.Id && this.Name == other.Name && this.Dept.Equals(other.Dept);
            return false;
        }
        #endregion
    }
}
