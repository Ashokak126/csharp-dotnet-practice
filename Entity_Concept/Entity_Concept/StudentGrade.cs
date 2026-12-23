//Q. In the Student class, add a Grade property calculated from Marks (75 and above = A, 50 to 74 = B, below 50 = C).
//Create two students and display both.


using System;
class StudentGrade : Person
{
    // Student fields
    public int Class;
    public string? Section;
    public int Fees;
    public int Marks;

    // Calculated Property
    public string Grade
    {
        get
        {
            if (Marks >= 75)
            {
                return "A";
            }
            else if (Marks >= 50)
            {
                return "B";
            }
            else
            {
                return "C";
            }
        }
    }
    public void DisplayGrade()
    {
        Console.WriteLine("===== STUDENT DETAILS =====");

        // Inherited fields from Person
        Console.WriteLine($"Id      : {Id}");
        Console.WriteLine($"Name    : {Name}");
        Console.WriteLine($"Address : {Address}");
        Console.WriteLine($"Phone   : {Phone}");

        // Student's own fields
        Console.WriteLine($"Class   : {Class}");
        Console.WriteLine($"Section : {Section}");
        Console.WriteLine($"Fees    : {Fees}");
        Console.WriteLine($"Marks   : {Marks}");
        Console.WriteLine($"Grade   : {Grade}");
    }

    static void Main()
    {
        StudentGrade s1 = new StudentGrade();

        s1.Id = 1;
        s1.Name = "Anil";
        s1.Address = "Hyderabad";
        s1.Phone = "9876500001";
        s1.Class = 10;
        s1.Section = "A";
        s1.Fees = 25000;
        s1.Marks = 82;


        StudentGrade s2 = new StudentGrade();

        s2.Id = 2;
        s2.Name = "Priya";
        s2.Address = "Vijayawada";
        s2.Phone = "9876500003";
        s2.Class = 10;
        s2.Section = "B";
        s2.Fees = 25000;
        s2.Marks = 58;

        
        s1.DisplayGrade();

        Console.WriteLine();

        s2.DisplayGrade();
    }
}
