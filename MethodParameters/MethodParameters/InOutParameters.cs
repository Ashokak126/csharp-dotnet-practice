//Write a C# program to find the factorial of a number using a ref parameter of type uint.

using System;

class InOutParameters
{
    void Factorial(ref uint n)
    {
        uint fact = 1;

        for (uint i = 1; i <= n; i++)
        {
            fact = fact * i;
        }

        n = fact;
    }

    static void Main()
    {
        InOutParameters obj = new InOutParameters();

        uint f = 5;

        Console.WriteLine("Value of f before execution of the method: " + f);

        obj.Factorial(ref f);

        Console.WriteLine("Value of f after execution of the method: " + f);
    }
}
