//Q.Write a C# program that returns the name, age and marks of a student from a method using a Tuple.

using System;

class StudentTuple
{
    static (string name, int age, double marks) GetStudent()
    {
        return ("Ravi", 21, 87.5);
    }

    static void Main()
    {
        var student = GetStudent();

        Console.WriteLine("Name: " + student.name);
        Console.WriteLine("Age: " + student.age);
        Console.WriteLine("Marks: " + student.marks);
    }
}
