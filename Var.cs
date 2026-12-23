using System;

class VarDynamic
{
    static void Main()
    {
        var i = 100;
        Console.WriteLine(i.GetType());

        var c = 'A';
        Console.WriteLine(c.GetType());

        var f = 45.67f;
        Console.WriteLine(f.GetType());

        var b = true;
        Console.WriteLine(b.GetType());

        var s = "Hello";
        Console.WriteLine(s.GetType());
    }
}