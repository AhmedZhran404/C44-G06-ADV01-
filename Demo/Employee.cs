using System.Diagnostics.CodeAnalysis;

namespace Demo
{

    internal class EmployeeIEqualityComparerByName : IEqualityComparer<Employee>
    {
        public bool Equals(Employee? x, Employee? y)
        {
           return x?.Name == y?.Name;
        }

        public int GetHashCode([DisallowNull] Employee obj)
        {
            return HashCode.Combine(obj.Name);
        }
    }


    internal class EmployeeComparerByName : IComparer<Employee>
    {
        public int Compare(Employee? x, Employee? y)
        {
            return x?.Name?.CompareTo(y?.Name) ?? (y is null ? 0 : -1);
        }
    }
    internal class EmployeeComparerByID : IComparer<Employee>
    {
        public int Compare(Employee? x, Employee? y)
        {
            return x?.Id.CompareTo(y?.Id) ?? (y is null ? 0 : -1);
        }
    }
    internal class /*struct*/ Employee : IEquatable<Employee> , IComparable<Employee>
    {
        #region Properties
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Salary { get; set; } 
        #endregion

        #region Implemenet Interface IComparable<>
        public int CompareTo(Employee? other)
        {
            if (other == null)
            {
                return 1;
            }

            return this.Salary.CompareTo(other.Salary);
        } 
        #endregion


        #region If Use Struct Employee
        /// public static bool operator ==(Employee left, Employee right)
        /// {
        ///     //return (left.Id == right.Id) && (left.Name == right.Name) && (left.Salary == right.Salary);
        ///     return left.Equals(right);
        /// }
        /// 
        /// public static bool operator !=(Employee left, Employee right)
        /// {
        ///     return !left.Equals(right);
        /// } 
        #endregion


        ///  Equals() Use (Object)
        /// public override bool Equals(object? obj) /*obj = new Employee() { Id = 10 , Name = "Ahmed" , Salary = 30000}*/
        /// {
        ///     // Employee? employee = (Employee?)obj; //Exciplict Casting
        ///                                          //Unsafe Casting: Compiler Can't Enforce Type Safety --> May Throw Exception[InvalidCastException]
        ///     // As Casting Operator
        ///     Employee? employee = obj as Employee;
        /// 
        ///     if (employee is null) 
        ///         return false;
        /// 
        ///     return   (this.Id.Equals(employee.Id)) 
        ///            && (this.Name?.Equals(employee.Name) ?? (employee.Name == null ? true : false)) 
        ///            && (this.Salary.Equals(employee.Salary));
        /// }

        #region Implement Interface IEquatable<> 
        public bool Equals(Employee? other)
        {
            if (other is null)
                return false;
            return (this.Id.Equals(other.Id))
                  && (this.Name?.Equals(other.Name) ?? (other.Name == null ? true : false))
                  && (this.Salary.Equals(other.Salary));
        }
        #endregion


        #region Override GetHashCode

        public override int GetHashCode()
        {
            ///(+)
            ///return   this.Id.GetHashCode() + this.Name?.GetHashCode() ?? default(int)  + this.Salary.GetHashCode();

            ///return   this.Id.GetHashCode() 
            ///       ^ this.Name?.GetHashCode() ?? default(int) 
            ///       ^ this.Salary.GetHashCode();

            /// Use Prime Numbers
            /// int hashValue = 11;
            /// hashValue = (hashValue * 7) + this.Id.GetHashCode();
            /// hashValue = (hashValue * 7) + this.Name?.GetHashCode() ?? default(int);
            /// hashValue = (hashValue * 7) + this.Salary.GetHashCode();
            /// return hashValue;

            // HashCode Struct
            return HashCode.Combine(this.Id, this.Name, this.Salary);

        }

        #endregion

        public override string ToString()
        {
            return $"Id: {Id} , Name: {Name} , Salary: {Salary}";
        }
        
         

    }
}
