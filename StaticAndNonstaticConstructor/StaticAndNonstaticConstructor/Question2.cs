//Q. Write a C# program to prove that a static constructor is called even when no object is created, and a non-static constructor is not called when no object is created.
//Create a class named Company that contains both constructors and the Main method.

using System;
class Company
{
    static Company()
    {
        Console.WriteLine("Static constructor is executed.");
    }
    public Company()
    {
        Console.WriteLine("Non-static constructor is executed.");
    }
    static void Main()
    {
        Console.WriteLine("Main method started.");
        Console.WriteLine("No object is created, so the non-static constructor is not called.");
    }
}