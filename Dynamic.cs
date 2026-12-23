using System;

class Dynamic
{
    static void Main()
    {
        dynamic i = 100;
        Console.WriteLine(i.GetType());

        dynamic c = 'A';
        Console.WriteLine(c.GetType());

        dynamic f = 45.67f;
        Console.WriteLine(f.GetType());

        dynamic b = true;
        Console.WriteLine(b.GetType());

        dynamic s = "Hello";
        Console.WriteLine(s.GetType());

        i = "Welcome";
        Console.WriteLine(i);
    }
}