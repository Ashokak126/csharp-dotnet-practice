//Question 1: Create a class named Student with two fields: RollNo(int) and Name(string).
//Define four overloaded constructors so that a Student object can be created in all possible combinations: without values, with only RollNo, with only Name, and with both RollNo and Name. Add a Display method that prints the values of both fields.


using System;

class Student
{
    public int RollNo;
    public string Name;

    // Constructor 1: No parameters
    public Student()
    {
    }

    // Constructor 2: Only RollNo
    public Student(int r)
    {
        RollNo = r;
    }

    // Constructor 3: Only Name
    public Student(string n)
    {
        Name = n;
    }

    // Constructor 4: Both RollNo and Name
    public Student(int r, string n)
    {
        RollNo = r;
        Name = n;
    }

    public void Display()
    {
        Console.WriteLine("RollNo: " + RollNo + ", Name: " + Name);
    }
}

class TestStudent
{
    static void Main()
    {
        Student s1 = new Student();
        s1.Display();

        Student s2 = new Student(101);
        s2.Display();

        Student s3 = new Student("Ravi");
        s3.Display();

        Student s4 = new Student(102, "Sita");
        s4.Display();
    }
}

