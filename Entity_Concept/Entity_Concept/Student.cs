//Q. Create a class Student that inherits from Person.
//Add the properties Class, Section, Fees, Marks. The object must display both the inherited and its own properties.


using System;

class Student : Person
{
      //  this is Student fields
    public int Class;
    public string Section;
    public int Fees;
    public int Marks;

    public void Display()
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
    }

    static void Main()
    {
        Student s = new Student();

         // Assigning inherited fields
        s.Id = 1;
        s.Name = "Anil";
        s.Address = "Hyderabad";
        s.Phone = "9876500001";

         // Assigning Student fields
        s.Class = 10;
        s.Section = "A";
        s.Fees = 25000;
        s.Marks = 82;

        s.Display();
    }
}
