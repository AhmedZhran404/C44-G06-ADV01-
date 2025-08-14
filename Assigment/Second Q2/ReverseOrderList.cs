using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Second_Q2
{
    internal static class ReverseOrderList<T> where T : IComparable<T>
    {

       public static T[] reverseOrderInPlace(T[] values)
       {
            int start = 0;
            int end = values.Length - 1;

            while (start < end)
            {
                T temp = values[start];
                values[start] = values[end];
                values[end] = temp;

                start++;
                end--;
            }
            return values;
        }
    }
}
