//Write a C# program to create a class Student with two members: int id and string name, and a method Display() that prints them. Create two instances s1 and s2 and test that they have separate memory.

using System;

class Student
{
    public int id;
    public string name;

    public void Display()
    {
        Console.WriteLine(id + " " + name);
    }
}

class Question3
{
    public static void Run()
    {
        Student s1 = new Student();
        Student s2 = new Student();

        s1.id = 101;
        s1.name = "Ravi";

        s2.id = 102;
        s2.name = "Sita";

        s1.Display();
        s2.Display();

        s1.name = "Kiran";

        s1.Display();
        s2.Display();
    }
}
