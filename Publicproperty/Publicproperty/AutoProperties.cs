using System;

namespace Publicproperty
{
    internal class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public double Salary { get; set; }

        static void Main()
        {
            Employee e = new Employee();

            Console.Write("Enter id: ");
            e.Id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter name: ");
            e.Name = Console.ReadLine();

            Console.Write("Enter salary: ");
            e.Salary = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine();

            Console.WriteLine($"Id: {e.Id}");
            Console.WriteLine($"Name: {e.Name}");
            Console.WriteLine($"Salary: {e.Salary}");

            Console.ReadLine();
        }
    }
}