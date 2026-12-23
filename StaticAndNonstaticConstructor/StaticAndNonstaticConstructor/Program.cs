//Q. Write a C# program to understand when a static constructor and a non-static constructor are called.
//Create a class named Student that contains both constructors and the Main method.

using System;
class Student
{
    static  Student()
    {
        Console.WriteLine("Static constructor is called.");
    }
    public Student()
    {
        Console.WriteLine("Non-static constructor is called.");
    }
    static void Main()
    {
        Console.WriteLine("Main method is called.");
        Student s1 = new Student();
        Student s2 = new Student();
    }
}