using System;

namespace FinalizerProject
{
    internal class Book
    {
        public Book()
        {
            Console.WriteLine("Book object created.");
        }
        ~Book()
        {
            Console.WriteLine("Book object destroyed.");
        }
        static void Main()
        {
            Book b1= new Book();
            Book b2 = new Book();
            b1 = null;

            GC.Collect();
            Console.ReadLine();
        }
    }
}
