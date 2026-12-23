using System;

namespace FinalizerProject
{
    internal class Person
    {
        public Person()
        {
            Console.WriteLine("Person created");
        }

        ~Person()
        {
            Console.WriteLine("Person destroyed");
        }
    }

    class Teacher : Person
    {
        public Teacher()
        {
            Console.WriteLine("Teacher created");
        }

        ~Teacher()
        {
            Console.WriteLine("Teacher destroyed");
        }
    }

    class Principal : Teacher
    {
        public Principal()
        {
            Console.WriteLine("Principal created");
        }

        ~Principal()
        {
            Console.WriteLine("Principal destroyed");
        }

        static void Main()
        {
            Principal p = new Principal();

            Console.ReadLine();
        }
    }
}

