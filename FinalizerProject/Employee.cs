using System;
using System.Net;

namespace FinalizerProject
{
    internal class Employee
    {
         string name;

        public Employee(string name)
        {
            this.name = name;
            Console.WriteLine($"{name} Created");
        }
        ~Employee()
        {

            Console.WriteLine($"{name} destroyed.");
        }
        static void Main()
        {
            Employee e1 = new Employee("Ravi");
            Employee e2 = new Employee("Sita"); 
            Employee e3 = new Employee("Kiran");
            e1 = null;
            e2 = null; 

            GC.Collect();
            Console.ReadLine();
        }
    }
}
