//Write a C# program that uses both the params keyword and default valued parameters in the same class, in two different methods.

using System;

class CombinedDemo
{
    static void AddAll(params int[] numbers)
    {
        int sum = 0;

        foreach (int n in numbers)
        {
            sum = sum + n;
        }

        Console.WriteLine("Sum is: " + sum);
    }

    static void Greet(string name, string message = "Welcome")
    {
        Console.WriteLine(message + " " + name);
    }

    static void Main()
    {
        AddAll(5, 10, 15);

        AddAll(1, 2, 3, 4, 5);

        Greet("Ravi");

        Greet("Sita", "Good Morning");
    }
}
