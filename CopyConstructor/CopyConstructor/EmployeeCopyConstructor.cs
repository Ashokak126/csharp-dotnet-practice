//Question: Create an Employee class with empId, empName and salary.
//Copy the original object and increase the salary of the copied object only.and show that the original object is not affected.


using System;

class Employee
{
    public int empId;
    public string empName;
    public double salary;

    // Parameterized Constructor
    public Employee(int id, string name, double sal)
    {
        empId = id;
        empName = name;
        salary = sal;
    }

    // Copy Constructor
    public Employee(Employee e)
    {
        empId = e.empId;
        empName = e.empName;
        salary = e.salary;
    }

    public void IncreaseSalary(double amount)
    {
        salary = salary + amount;
    }

    public void Display()
    {
        Console.WriteLine("Employee Id   : " + empId);
        Console.WriteLine("Employee Name : " + empName);
        Console.WriteLine("Salary        : " + salary);
    }
}

class Test1
{
    static void Main()
    {
        Console.Write("Enter Employee Id   : ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Employee Name : ");
        string name = Console.ReadLine();

        Console.Write("Enter Salary        : ");
        double salary = Convert.ToDouble(Console.ReadLine());

        Employee e1 = new Employee(id, name, salary);

        Employee e2 = new Employee(e1);

        Console.Write("Enter amount to add : ");
        double amount = Convert.ToDouble(Console.ReadLine());

        e2.IncreaseSalary(amount);

        Console.WriteLine("\nOriginal Object (e1)");
        e1.Display();

        Console.WriteLine("\nCopied Object (e2) after increasing salary");
        e2.Display();
    }
}
