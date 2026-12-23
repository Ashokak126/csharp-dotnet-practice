using System;

class IsOperator
{
    static void Main()
    {
        object a = "Hello";
        object b = 100;

        Console.WriteLine(a is string);
        Console.WriteLine(b is int);
        Console.WriteLine(a is int);
    }
}