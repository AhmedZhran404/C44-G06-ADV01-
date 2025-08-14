using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Last_Q
{
    internal class FixedSizeList<T>
    {
        public int FixedSize { get; set; }

        public T[] Values { get; set; }

        private int counter {get; set;}

        public FixedSizeList(int fixedSize) 
        {
            this.Values = new T[fixedSize];
        }
        
        public void AddInArray(T Elemenet)
        {
            if(counter < Values.Length)
            {
             this.Values[counter] = Elemenet; 
             counter++;
             Console.WriteLine("---- Element Added -----");
            }
            else
            {
                throw new Exception("List Is Full");
            }
        }

        public T GetElement(int index)
        {
            if(index >= 0 || index < Values.Length)
            {
                return Values[index];
            }
            else
            {
                
                throw new Exception("Index outSide Range");
            }
        }

        public void retriveAllElement()
        {
            Console.WriteLine("-----------------------");
            foreach (T Elemenet in Values)
            {
                Console.WriteLine($"{Elemenet} ");
            }
            Console.WriteLine("-----------------------");
        }
    }
}
