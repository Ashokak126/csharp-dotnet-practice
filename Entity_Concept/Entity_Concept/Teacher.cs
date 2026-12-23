//Q. Create a class Student that inherits from Person. Add the properties Class, Section, Fees, Marks.
//The object must display both the inherited and its own properties.

using System;

class Teacher : Person
{
    public string Qualification;
    public string Subject;
    public int Salary;
    public string Designation;

    public void DisplayTeacher()
    {
        Console.WriteLine("===== TEACHER DETAILS =====");

        Console.WriteLine($"Id            : {Id}");
        Console.WriteLine($"Name          : {Name}");
        Console.WriteLine($"Address       : {Address}");
        Console.WriteLine($"Phone         : {Phone}");

        Console.WriteLine($"Qualification : {Qualification}");
        Console.WriteLine($"Subject       : {Subject}");
        Console.WriteLine($"Salary        : {Salary}");
        Console.WriteLine($"Designation   : {Designation}");
    }

    static void Main()
    {
        Teacher t = new Teacher();

        t.Id = 201;
        t.Name = "Sunita Rao";
        t.Address = "Warangal";
        t.Phone = "9876500002";

        t.Qualification = "M.Sc B.Ed";
        t.Subject = "Maths";
        t.Salary = 45000;
        t.Designation = "Senior Teacher";

        t.DisplayTeacher();
    }
}