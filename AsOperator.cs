using System;

class AsOperator
{
    static void Main()
    {
        object a = "Hello";
        object b = 100;

        string s1 = a as string;
        string s2 = b as string;

        Console.WriteLine(s1);
        Console.WriteLine(s2);
    }
}