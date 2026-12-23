//Q. Create two Student objects and one Teaching object. Print the type of each using GetType,
//print the result of ToString for the first Student, and compare using Equals.
//Inheritance from Object class

using System;

namespace ConsoleApp
{
    class Student
    {
        public int Id = 101;
        public string Name = "Ravi";
        static void Main()
        {
            Student s = new Student();

            Console.WriteLine(s.GetType());  //tells the class name.
            Console.WriteLine(s.ToString()); //returns clas name by default
            Console.WriteLine(s.Equals(s));   //checks whether two references point to the same object by default.
        }
    }
}