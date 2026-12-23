//Q. Create a class named Student. It should have one non-static variable to store the student's name and one static variable to store the college name (the same for all students), set to "ABC College".
//Add a non-static method that displays the student's name along with the college name, and a static method that displays only the college name.
//In the Main method of a separate class, read the student's name from the keyboard, create an object of Student, and call both methods in the correct way.


using System;

class Student
{
    public string? StudentName;
    public static string CollegeName = "ABC College";

    // Non-static method
    public void Display()
    {
        Console.WriteLine($"Student Name: {StudentName}");
        Console.WriteLine($"College Name: {CollegeName}");
    }

    // Static method
    public static void Display1()
    {
        Console.WriteLine($"College Name: {Student.CollegeName}");
    }
}

class Test
{
    static void Main()
    {
        Student s1 = new Student();

        Console.Write("Enter student name: ");
        s1.StudentName = Console.ReadLine();

        // Calling non-static method using object
        s1.Display();

        // Calling static method using class name
        Student.Display1();
    }
}
