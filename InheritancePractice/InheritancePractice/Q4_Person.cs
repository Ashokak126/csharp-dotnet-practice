//Q. Write a C# console application to show how a child class variable can be initialized by using a parent class reference, but only when that parent reference was originally created from the same child class instance.
//Perform the conversion in two ways: using an explicit cast and using the as keyword.

using System;
class Person
{
    public void ShowName()
    {
        Console.WriteLine("Person name is Ravi");
    }
}
    class Student:Person
    {
        public void ShowCourse()
        {
            Console.WriteLine("Student is C#.NET");
        }
        static void Main()
        {
            Student s1 = new Student();
            Person p1 = s1;

            // Explicit casting
            Student obj1 = (Student)p1;

            // Using as keyword
            Student obj2 = p1 as Student;

            obj1.ShowName();
            obj1.ShowCourse();

            obj2.ShowName();
            obj2.ShowCourse();

        }
    
     }