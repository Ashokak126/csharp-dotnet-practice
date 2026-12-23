using System;
class Student
{
    public int marks;
    public readonly int rollNo;

    public Student(int m, int r)
    {
        marks = m;
        rollNo = r;
    }
    static void Main()
    {
        Student s1 = new Student(65, 101);
        Student s2 = new Student(80, 102);

        Console.WriteLine($" Marks: {s1.marks}, rollNo: {s1.rollNo}");
        Console.WriteLine($" Marks: {s2.marks}, rollNo: {s2.rollNo}");

        s1.marks = 90;
        s2.marks = 95;
        // s1.rollNo = 105;
        // s2.rollNo = 106;
        Console.WriteLine("After modification");


        Console.WriteLine($"Roll No: {s1.rollNo}, Marks: {s1.marks}");
        Console.WriteLine($"Roll No: {s2.rollNo}, Marks: {s2.marks}");

    }

}