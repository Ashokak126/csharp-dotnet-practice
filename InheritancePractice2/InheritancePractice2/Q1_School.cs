//Q. Create the classes Person, Student, Staff, Teaching and NonTeaching using inheritance.
//Create one object of Student, Teaching and NonTeaching, set the values given below,and print all details of each object.
//Multilevel + hierarchical inheritance

using System;

namespace ConsoleApp.Q1
{
    class Person
    {
        public int Id;
        public string Name;
        public long Phone;
        public string Address;

        public void DisplayPerson()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Phone: {Phone}, Address: {Address}");
        }
    }
    class Student : Person
    {
        public int Class;
        public string Section;
        public double Marks;
        public int Fees;
        public void Display()
        {
            Console.WriteLine("\n--- Student ---");
            DisplayPerson();
            Console.WriteLine($"Class: {Class}, Section: {Section}, Marks: {Marks}, Fees: {Fees}");
        }
    }
    class Staff : Person
    {
        public string Designation;
        public int Salary;
    }
    class Teaching : Staff
    {
        public string Subject;
        public string Qualification;

        public void Display()
        {
            Console.WriteLine("\n--- Teaching Staff ---");
            DisplayPerson();
            Console.WriteLine($"Designation: {Designation}, Salary: {Salary}, Subject: {Subject}, Qualification: {Qualification}");
        }
    }
    class NonTeaching : Staff
    {
        public string Dname;
        public int MgrId;

        public void Display()
        {
            Console.WriteLine("\n--- Non-Teaching Staff ---");
            DisplayPerson();
            Console.WriteLine($"Designation: {Designation}, Salary: {Salary}, Dname: {Dname}, MgrId: {MgrId}");
        }
    }

    class Program
    {
        static void Main()
        {
            Student s = new Student();
            s.Id = 1;
            s.Name = "Ravi";
            s.Phone = 9876543210;
            s.Address = "Hyderabad";
            s.Class = 10;
            s.Section = "A";
            s.Marks = 85.5;
            s.Fees = 12000;

            Teaching t = new Teaching();
            t.Id = 101;
            t.Name = "Anita";
            t.Phone = 9123456780;
            t.Address = "Warangal";
            t.Designation = "Lecturer";
            t.Salary = 50000;
            t.Subject = "Maths";
            t.Qualification = "MSc";

            NonTeaching n = new NonTeaching();
            n.Id = 201;
            n.Name = "Kiran";
            n.Phone = 9988776655;
            n.Address = "Hyderabad";
            n.Designation = "Clerk";
            n.Salary = 30000;
            n.Dname = "Accounts";
            n.MgrId = 101;

            s.Display();
            t.Display();
            n.Display();
        }
    }
}