using System;

class NullCoalescing
{
    static void Main()
    {
        string name = null;

        string result = name ?? "Guest";

        Console.WriteLine(result);
    }
}