//Q. Create classes A and B, each with a method named Show.
//Try to create class C that inherits from both A and B, and observe what the compiler says.
//Multiple Inheritance – Not Supported for Classes

using System;

namespace ConsoleApp.Q5
{
    class A
    {
        public void Show()
        {
            Console.WriteLine("A");
        }
    }

    class B
    {
        public void Show()
        {
            Console.WriteLine("B");
        }
    }

    // class C : A, B
    // Compile-time error: A class cannot have multiple base classes.

    class C
    {
        static void Main()
        {
            A a = new A();
            B b = new B();

            a.Show();
            b.Show();
        }
    }
}
