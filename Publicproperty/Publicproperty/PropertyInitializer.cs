using System;

namespace Publicproperty
{
    internal class Company
    {
        public string Country { get; private set; }

        public string Continent { get; } = "Asia";

        public Company()
        {
            Country = "India";
        }

        static void Main()
        {
            Company c = new Company();

            Console.WriteLine($"Country: {c.Country}");

            Console.WriteLine($"Continent: {c.Continent}");

            Console.ReadLine();
        }
    }
}