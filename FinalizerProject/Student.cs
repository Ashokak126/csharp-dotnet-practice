using System;

namespace FinalizersProject
{
    internal class Student
    {
        public Student()
        {
            Console.WriteLine("Student object created.");
        }
        ~Student()
        {
            Console.WriteLine("Student object destroyed.");
        }
        static void Main()
        {
            Student s1 = new Student();
            Console.ReadLine();

        }
    }
}
