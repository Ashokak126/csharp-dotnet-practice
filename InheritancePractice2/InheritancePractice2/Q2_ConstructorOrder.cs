//Q.Create a three-level chain Person, then Staff, then Teaching. Each class has a default (parameter-less) constructor that prints a message.
//Create an object of Teaching only.
//Constructor Calling Order  or Multilevel Inheritance

using System;

namespace ConsoleApp.Q2
{
    class Person
    {
        public Person()
        {
            Console.WriteLine("Person constructor is called.");
        }
    }

    class Staff : Person
    {
        public Staff()
        {
            Console.WriteLine("Staff constructor is called.");
        }
    }

    class Teaching : Staff
    {
        public Teaching()
        {
            Console.WriteLine("Teaching constructor is called.");
        }
        static void Main()
        {
            Teaching t = new Teaching();
        }
    }
}