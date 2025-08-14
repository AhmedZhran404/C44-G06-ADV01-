using Assigment.Fisrt_Question;
using Assigment.Last_Q;
using Assigment.Second_Q2;
using System.Runtime.CompilerServices;

namespace Assigment
{
    internal class Program
    {
        #region Q3


        static int[] ReturnEvenNumber(int[] values)
        {
            // Step 1: count even numbers
            int count = 0;
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] % 2 == 0)
                {
                    count++;
                }
            }

            // Step 2: create array of correct size and fill it
            int[] result = new int[count];
            int index = 0;
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] % 2 == 0)
                {
                    result[index] = values[i];
                    index++;
                }
            }

            return result;
        }

        #endregion
        static void Main(string[] args)
        {

            #region Q1
            /*
               1. create a generic Range<T> class that represents a range of values from a
                  minimum value to a maximum value. The range should support basic
                  operations such as checking if a value is within the range and determining
                  the length of the range.
                  Requirements:
                  1. Create a generic class named Range<T> where T represents the type of
                  values.
                  2. Implement a constructor that takes the minimum and maximum values
                  to define the range.
                  3. Implement a method IsInRange(T value) that returns true if the given
                  value is within the range, otherwise false.
                  4. Implement a method Length() that returns the length of the range (the
                  difference between the maximum and minimum values).
                  5. Note: You can assume that the type T used in the Range<T> class
                  implements the IComparable<T> interface to allow for comparisons.
               */


            // Range<int> range = new Range<int>(20 , 40);        
            // Console.WriteLine(range.IsInRange(25));  // True
            // Range<double> range01 = new Range<double>(20.44 , 44.44);
            // Console.WriteLine(range01.IsInRange(25.3334)); // True
            // 
            // Employee employee01 = new Employee(10 ,"Ahmed" , 6000 );
            // Employee employee02 = new Employee(10 ,"Ahmed" , 5000 );
            // Employee employee03 = new Employee(10 ,"Ahmed" , 10000 );
            // 
            // Range<Employee> range02 = new Range<Employee>(employee02 , employee03);
            // bool isRange = range02.IsInRange(employee01);
            // if (isRange)
            // {
            //     Console.WriteLine("Employee01 between two and three");
            // }
            // else
            // {
            //     Console.WriteLine("Employee01 not between two and three");
            // }
            // 
            //  Console.WriteLine(range02.Length()); // 10000 - 5000 => 5000 
            #endregion

            #region Q2

            /*
             You are given an ArrayList containing a sequence of elements. try to
                reverse the order of elements in the ArrayList in-place(in the same
                arrayList) without using the built-in Reverse. Implement a function that
                takes the ArrayList as input and modifies it to have the reversed order of
                elements.
             */

             Employee[] employees = new Employee[]
             {
                 new Employee(10 , "Ahmed" , 20000),
                 new Employee(20 , "Mohamed" , 30000),
                 new Employee(30 , "Hamza" , 40000),
             };
             
             int[] nums = { 1, 2, 3, 4, 5 };
             
             int[] values = ReverseOrderList<int>.reverseOrderInPlace(nums);
             foreach (int i in values) 
             {
                 Console.Write($"{i} == "); // 5 == 4 == 3 == 2 == 1 
             }
             Employee[] values01 = ReverseOrderList<Employee>.reverseOrderInPlace(employees);
             foreach (Employee employee in values01)              // Id: 30 , Name: Hamza , Salary: 40000
             {                                                  // Id: 20 , Name: Mohamed , Salary: 30000
                 Console.WriteLine(employee.ToString());        // Id: 10 , Name: Ahmed , Salary: 20000
             }


            #endregion

            #region Q3

            /*
             3. You are given a list of integers. Your task is to find and return a new list 
                containing only the even numbers from the given list. 
             */

             int[] nums01 = { 1, 2, 3, 4, 5, 6, 7 };
             
             int[] result = ReturnEvenNumber(nums01);
             
             foreach (int i in result) 
             {
                 Console.Write($"{i} ");
             }

            #endregion

            #region Q4

            /*
              implement a custom list called FixedSizeList<T> with a predetermined 
              capacity. This list should not allow more elements than its capacity and 
              should provide clear messages if one tries to exceed it or access invalid 
              indices. 
              Requirements: 
              1. Create a generic class named FixedSizeList<T>. 
              2. Implement a constructor that takes the fixed capacity of the list as a  
              parameter. 
              3. Implement an Add method that adds an element to the list, but throws 
              an exception if the list is already full. 
              4. Implement a Get method that retrieves an element at a specific index in 
              the list but throws an exception for invalid indices.
             */

             FixedSizeList<int> fixedSizeList = new FixedSizeList<int> (5);
             fixedSizeList.AddInArray (1); // ---- Element Added -----
             fixedSizeList.AddInArray (2); // ---- Element Added -----
             fixedSizeList.AddInArray (3); // ---- Element Added -----
             fixedSizeList.AddInArray (4); // ---- Element Added -----
             fixedSizeList.AddInArray (5); // ---- Element Added -----
             Console.WriteLine(fixedSizeList.GetElement(3));  
             
             fixedSizeList.retriveAllElement();


            FixedSizeList<Employee> fixedSizeList01 = new FixedSizeList<Employee>(3);
            fixedSizeList01.AddInArray(new Employee(10, "Ahmed", 20000));
            fixedSizeList01.AddInArray(new Employee(20, "Mohamed", 30000));
            fixedSizeList01.AddInArray(new Employee(30, "Hamza", 40000));
            fixedSizeList01.retriveAllElement();
            Console.WriteLine(fixedSizeList01.GetElement(2));




            #endregion
        }
    }
}
