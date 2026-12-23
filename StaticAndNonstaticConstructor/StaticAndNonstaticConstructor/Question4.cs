//Q. Write a C# program in which a static constructor initializes a static field and a parameterized non-static constructor initializes the non-static fields.
//Create a class named Employee that contains the fields, both constructors, a Display method and the Main method.


using System;

class Employee
{
    static string companyName;

    int empId;
    string empName;
    
    static Employee()
    {
        companyName = "NareshIT";
        Console.WriteLine("Static constructor is called.");
    }

    public Employee(int id, string name)
    {
        empId = id;
        empName = name;

        Console.WriteLine($"Non-static constructor is called for employee {id}.");
    }
    public void Display()
    {
        Console.WriteLine($"Id : {empId}, Name : {empName}, Company : {companyName}");
    }

    static void Main()
    {
        Console.WriteLine("Main method is called.");

        Employee e1 = new Employee(101, "Ravi");
        Employee e2 = new Employee(102, "Sita");
        Employee e3 = new Employee(103, "Kiran");

        e1.Display();
        e2.Display();
        e3.Display();
    }
}
