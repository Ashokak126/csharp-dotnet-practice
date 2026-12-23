//Write a C# program to find the square of a number using the ref keyword, so that the same variable holds the square after the method call.

using System;

class RefSquare
{
    static void Square(ref int num)
    {
        num = num * num;
    }

    static void Main()
    {
        int n = 7;

        Console.WriteLine("Value before method call: " + n);

        Square(ref n);

        Console.WriteLine("Value after method call: " + n);
    }
}
