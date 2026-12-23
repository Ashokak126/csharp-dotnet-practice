//Q. Write a C# console application to demonstrate that a child class variable can never be initialized by using a parent class instance, either implicitly or explicitly.


using System;

class Employee
{
    public void Work()
    {
        Console.WriteLine("Employee is working");
    }
}

class Manager : Employee
{
    public void Approve()
    {
        Console.WriteLine("Manager approves the request");
    }

    static void Main()
    {
        // Parent class object
        Employee e = new Employee();

        // Implicit conversion is not allowed
        // Manager m1 = e;
        // Compile-time error: Cannot convert Employee to Manager.

        // Explicit conversion
        try
        {
            Manager m2 = (Manager)e;
        }
        catch (InvalidCastException)
        {
            Console.WriteLine("Parent instance cannot be converted to child class");
        }

        // Child object stored in parent reference
        Employee emp = new Manager();

        // Convert parent reference back to child
        Manager m3 = (Manager)emp;

        m3.Work();
        m3.Approve();
    }
}
