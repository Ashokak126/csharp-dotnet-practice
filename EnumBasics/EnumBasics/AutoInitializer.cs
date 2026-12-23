
using System;
namespace EnumBasics
{
    internal class Book
    {
        public string? Title { get; set; } = "Unknown";
        public int pages { get; } = 100;

        static void Main()
        {
            Book b = new Book();
            Console.WriteLine($"Title: {b.Title}");
            Console.WriteLine($"Pages: {b.pages}");

            Console.Write("enter title: ");
            b.Title=Console.ReadLine();

            Console.WriteLine($"Title: {b.Title}");
        }
    }
}
