using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Fisrt_Question
{
    internal  class Range<T> where T : IComparable<T>
    {

        public T MinValue { get; set; }
        public T MaxValue { get; set; }


        public Range(T minValue ,T maxValue)
        {
            this.MinValue = minValue;
            this.MaxValue = maxValue;
            
        }

        public bool IsInRange(T value)
        {
            if(value is not null)
            {
                if (value.CompareTo(MinValue) > 0 && value.CompareTo(MaxValue) < 0)
                {
                   return true;
                }
            }
            return false;
        }


        public decimal Length()
        {
            if (typeof(T) == typeof(Employee))
            {
                Employee? MinEmp = MinValue as Employee;
                Employee? MaxEmp = MaxValue as Employee;

                if (MinEmp != null && MaxEmp != null)
                    return MaxEmp.Salary - MinEmp.Salary;
                else
                    return 0;
            }
            else
            {
                return Convert.ToDecimal(MaxValue) - Convert.ToDecimal(MinValue);
            }

        }


    }
}
