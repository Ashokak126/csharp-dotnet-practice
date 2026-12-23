//Q. Make the Person constructor take Id, Name, Phone and Address. Make the Student constructor take those four values plus Class, Section, Marks and Fees, and pass the first four to Person using the base keyword.
//Print a message in each constructor.
//Single Inheritance + base keyword


using System;

namespace ConsoleApp.Q3
{
    class Person
    {
        public Person(int id, string name, long phone, string address)
        {
            Console.WriteLine($"Person constructor is called: {name}");
        }
    }
    class Student : Person
    {
        public Student(int id, string name, long phone, string address,
                       int cls, string section, double marks, int fees)
            : base(id, name, phone, address)
        {
            Console.WriteLine($"Student constructor is called: Class {cls}, Section {section}");
        }
        static void Main()
        {
            Student s = new Student(1, "Ravi", 9876543210, "Hyderabad", 10, "A", 85.5, 12000);
        }
    }
}
