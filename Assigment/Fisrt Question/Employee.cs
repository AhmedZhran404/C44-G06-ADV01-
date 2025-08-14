using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment.Fisrt_Question
{
    internal class Employee : IComparable<Employee>
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Salary { get; set; }


        public Employee(int id , string name , decimal salary)
        {
            this.Salary = salary;
            Id = id;
            Name = name;
        }
        public int CompareTo(Employee? other)
        {

            if(other != null)
            {
                return this.Salary.CompareTo(other.Salary);
            }
            return 1;
        }

        public override string ToString()
        {
            return $"Id: {Id} , Name: {Name} , Salary: {Salary}";
        }


    }
}
