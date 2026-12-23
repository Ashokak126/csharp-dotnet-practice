//Question: Create a Student class with studentId, studentName and marks.
//Use a parameterized constructor and a copy constructor to create and display two objects.


using System;

class Student
{
    public int studentId;
    public string studentName;
    public int marks;

    // Parameterized Constructor
    public Student(int id, string name, int m)
    {
        studentId = id;
        studentName = name;
        marks = m;
    }

    // Copy Constructor
    public Student(Student s)
    {
        studentId = s.studentId;
        studentName = s.studentName;
        marks = s.marks;
    }

    public void Display()
    {
        Console.WriteLine("Student Id   : " + studentId);
        Console.WriteLine("Student Name : " + studentName);
        Console.WriteLine("Marks        : " + marks);
    }
}

class Test
{
    static void Main()
    {
        Console.Write("Enter Student Id   : ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Student Name : ");
        string name = Console.ReadLine();

        Console.Write("Enter Marks        : ");
        int marks = Convert.ToInt32(Console.ReadLine());

        Student s1 = new Student(id, name, marks);

        Student s2 = new Student(s1);

        Console.WriteLine("\nOriginal Object (s1)");
        s1.Display();

        Console.WriteLine("\nCopied Object (s2)");
        s2.Display();
    }
}
