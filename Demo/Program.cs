namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region SWAP: Example 01

            #region Poor use of overloading
            /// int A = 3, B = 5;
            /// Console.WriteLine($"A = {A}");   // 3
            /// Console.WriteLine($"B = {B}");   // 5
            /// Helper.SWAP( ref A, ref B);                    
            /// Console.WriteLine($"A = {A}");   // 5
            /// Console.WriteLine($"B = {B}");   // 3

            /// double K = 3.3, L = 4.4;
            /// Console.WriteLine($"K = {K}"); // K = 3.3
            /// Console.WriteLine($"L = {L}"); // L = 4.4
            /// Helper.SWAP(ref K, ref L); // ========= SWAP ==========
            /// Console.WriteLine($"K = {K}"); // K = 4.4
            /// Console.WriteLine($"L = {L}"); // L = 3.3

            /// Point point01 = new Point(10 , 20);
            /// Point point02 = new Point(50 , 60);
            /// 
            /// Console.WriteLine(point01.ToString()); // X = 10 , Y = 20
            /// Console.WriteLine(point02.ToString()); // X = 50 , Y = 60
            /// 
            /// Helper.SWAP(ref point01,ref point02); // ========= SWAP ==========
            /// 
            /// Console.WriteLine(point01.ToString()); // X = 50 , Y = 60
            /// Console.WriteLine(point02.ToString()); // X = 10 , Y = 20

            #endregion

            #region Use Object Instead Of Generics

            /// object A = 3, B = 5; // Boxing
            /// Console.WriteLine($"A = {A}");
            /// Console.WriteLine($"B = {B}");
            /// Helper.SWAP(ref A, ref B);
            /// Console.WriteLine($"A = {A}");
            /// Console.WriteLine($"B = {B}");
            /// 
            /// 
            /// object K = 3.3, L = 4.4;
            /// Console.WriteLine($"K = {K}"); // K = 3.3
            /// Console.WriteLine($"L = {L}"); // L = 4.4
            /// Helper.SWAP(ref K, ref L); // ========= SWAP ==========
            /// Console.WriteLine($"K = {K}"); // K = 4.4
            /// Console.WriteLine($"L = {L}"); // L = 3.3

            #endregion

            #region Generics

            // int A01 = 10 , B01 = 20;
            // Console.WriteLine($"A = {A01}"); // A = 10
            // Console.WriteLine($"B = {B01}"); // B = 20
            // Helper.SWAP(ref A01, ref B01); // ========= SWAP ==========
            // Console.WriteLine($"A = {A01}"); // A = 20
            // Console.WriteLine($"B = {B01}"); // B = 10
            // 
            // Console.WriteLine("====================================");
            // double W = 10 , Z = 20;
            // Console.WriteLine($"A = {W}"); // A = 10
            // Console.WriteLine($"B = {Z}"); // B = 20
            // Helper.SWAP<double>(ref W, ref Z); // ========= SWAP ==========
            // Console.WriteLine($"A = {W}"); // A = 20
            // Console.WriteLine($"B = {Z}"); // B = 10
            // 
            // Console.WriteLine("====================================");
            // 
            // Point point03 = new Point(10, 20);
            // Point point04 = new Point(50, 60);
            // 
            // Console.WriteLine(point03.ToString());
            // Console.WriteLine(point04.ToString());
            // 
            // Helper.SWAP/*<Point>*/(ref point03, ref point04);
            // 
            // Console.WriteLine(point03.ToString());
            // Console.WriteLine(point04.ToString());



            #endregion

            #endregion



            #region Generic Search - Example 02
            // int[] numbers = { 1, 2, 3, 4, 5, 6, 7 };
            // int index = Helper.LinearSearch(numbers, 4);
            // Console.WriteLine($"Index = {index}");

            ///Employee employee01 = new Employee() { Id = 10 , Name = "Ahmed" , Salary = 30000 };
            ///Employee employee02 = new Employee() { Id = 10 , Name = "Ahmed" , Salary = 30000};
            ///
            ///Console.WriteLine($"GetHasshCode01 {employee01.GetHashCode()}"); // GetHasshCode01 1975973680
            ///Console.WriteLine($"GetHasshCode02 {employee01.GetHashCode()}"); // GetHasshCode02 1975973680
            ///
            ///if (employee01.Equals(employee02))
            ///if(employee01 == employee02)
            ///{
            ///    Console.WriteLine("Equals");
            ///}
            ///else
            ///{
            ///    Console.WriteLine("!Equals");
            ///}

            //int[] numbers = [1,2,3,4,5,6,7,8];
            //
            //int result = Helper<int>.LinearSearch(numbers , 5);
            //Console.WriteLine($"Result = {result}");


            //Employee[] employees =
            //{
            //     new Employee() { Id = 10 , Name = "Ahmed" , Salary = 30000},
            //     new Employee() { Id = 20 , Name = "Mohamed" , Salary = 50000},
            //     new Employee() { Id = 30 , Name = "Hamza" , Salary = 60000},
            //     new Employee() { Id = 40 , Name = "Osama" , Salary = 30000}
            // };
            //int index = Helper<Employee>.LinearSearch(employees, new Employee() { Id = 20, Name = "Mohamed", Salary = 50000 });
            //Console.WriteLine(index);
            //int index = Helper<Employee>.LinearSearch( employees,  new Employee() {Name = "Mohamed"} , new EmployeeIEqualityComparerByName());
            //Console.WriteLine(index);
            #region With Delegite
            /// int index = Helper<Employee>.LinearSearch(
            ///                                    employees,
            ///                                    new Employee() { Name = "Mohamed" },
            ///                                    delegate (Employee X, Employee Y) { return X.Name == Y.Name; }
            ///                                     );
            /// 
            /// Console.WriteLine($"Index = {index}"); // Index = 1 
            #endregion


            #endregion

            #region Equality ( == , Equals() ) && GetHashCode()
            ///Employee employee01 = new Employee() { Id = 10 , Name = "Ahmed" , Salary = 6_000 };
            ///Employee employee02 = new Employee() { Id = 10 , Name = "Ahmed" , Salary = 6_000 };
            ///
            ///Console.WriteLine($"GetHashCode01: {employee01.GetHashCode()}"); // GetHashCode01: 54267293
            ///Console.WriteLine($"GetHashCode02: {employee02.GetHashCode()}"); // GetHashCode02: 18643596
            ///
            /// If Employee is Class
            ///if(employee01.Equals(employee02)) // Based On Value
            ///if (employee01 == employee02) // Based On Reference 
            ///{
            ///    Console.WriteLine("Equals");
            ///}
            ///else
            ///{
            ///    Console.WriteLine("!Equals");
            ///}

            //Employee employee01 = new Employee() { Id = 1000, Name = "Ahmed", Salary = 10 };
            //Employee employee02 = new Employee() { Id = 1000, Name = "Ahmed", Salary = 10 };

            /// Console.WriteLine(employee01.GetHashCode()); // -593609966
            /// Console.WriteLine(employee02.GetHashCode()); // -593609966
            /// 
            /// if (employee01.Equals(employee02))
            /// {
            ///     Console.WriteLine("EQUALS");        // EQUALS
            /// }
            /// else { Console.WriteLine("!EQUALS"); }

            // HashSet<Employee> employeeHashSet = new HashSet<Employee>();
            // employeeHashSet.Add(employee01);
            // employeeHashSet.Add(employee02);
            // foreach (Employee employee in employeeHashSet)
            // {
            //     Console.WriteLine(employee.GetHashCode()); // 1268349898 --> One HashCode
            // } 
            #endregion


            #region BubbleSort Example

            // Employee[] employees =
            // {
            //      new Employee() { Id = 40 , Name = "Ahmed" , Salary = 70000},
            //      new Employee() { Id = 20 , Name = "Mohamed" , Salary = 50000},
            //      new Employee() { Id = 30 , Name = "Zamza" , Salary = 60000},
            //      new Employee() { Id = 50 , Name = "Osama" , Salary = 30000}
            // };

            // Helper<Employee>.BubbleSort(employees);
            // foreach (Employee employee in employees) 
            // {
            //     Console.WriteLine(employee.ToString());
            // }
            //-----------------------------------------------------
            // Helper<Employee>.BubbleSort(employees , new EmployeeComparerByID());
            // foreach (Employee employee in employees)        // Id: 20 , Name: Mohamed , Salary: 50000
            // {                                               // Id: 30 , Name: Zamza , Salary: 60000
            //     Console.WriteLine(employee.ToString());     // Id: 40 , Name: Ahmed , Salary: 70000
            // }                                               // Id: 50 , Name: Osama , Salary: 30000

            //-----------------------------------------------------
            // Helper<Employee>.BubbleSort(employees , new EmployeeComparerByName());
            // foreach (Employee employee in employees)           // Id: 40 , Name: Ahmed , Salary: 70000
            // {                                                  // Id: 20 , Name: Mohamed , Salary: 50000
            //     Console.WriteLine(employee.ToString());        // Id: 50 , Name: Osama , Salary: 30000
            // }                                                  // Id: 30 , Name: Zamza , Salary: 60000
            //-----------------------------------------------------
            // Helper<Employee>.BubbleSort(employees , delegate (Employee X , Employee Y)
            //  {
            //      return X?.Name?.CompareTo(Y?.Name) == 1;
            //  }
            //  );
            // Helper<Employee>.BubbleSort(employees, (X , Y) => X?.Id.CompareTo(Y?.Id) == 1);
            // foreach (Employee employee in employees)
            // {
            //     Console.WriteLine(employee.ToString());
            // }
            //------------------------------------------------------
        
            


            #endregion

        }
    }
}
