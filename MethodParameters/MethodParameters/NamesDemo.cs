//Write a C# program to display any number of names using the params keyword.

using System;

class NamesDemo
{
    static void ShowNames(params string[] names)
    {
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
    }

    static void Main()
    {
        ShowNames("Ravi", "Sita");

        ShowNames("Anil", "Kiran", "Meena", "Raju");
    }
}
