using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_9_Csharp
{
    internal class Helper2<T>
    {
        #region Problem 8,12
        public static int SearchArray(T[] Arr, T value)
        {
            for (int i = 0; i < Arr.Length; i++)
            {
                if (Arr[i].Equals(value))
                {
                    return i; // return index if found
                }
            }
            return -1;// not found
        }
        #endregion



        #region Problem 9
        //public static T Max<T>(T ValueOne, T ValueTwo) where T : IComparable<T> 
        //{
        //    if(ValueOne.CompareTo(ValueTwo) > 0)
        //        return ValueOne;
        //    else 
        //        return ValueTwo;
        //}
        #endregion



        #region Problem 10
        //public static T[] ReplaceArray<T>(T[] Arr, T OldValue, T NewValue) where T : IComparable<T>
        //{
        //    for (int i = 0; i < Arr.Length; i++)
        //    {
        //        if (Arr[i].CompareTo(OldValue) == 0)
        //        {
        //            Arr[i] = NewValue;
        //        }
        //    }
        //    return Arr;
        //}
        #endregion


    }
}
