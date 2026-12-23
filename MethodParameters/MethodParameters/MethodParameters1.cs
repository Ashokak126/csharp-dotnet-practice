//Write a C# program to add any number of values using the params keyword.

using System;

class MethodParameters1
{
    static void AddParams(params double[] numbers)
    {
        double sum = 0;

        foreach (double n in numbers)
        {
            sum = sum + n;
        }

        Console.WriteLine("Sum of " + numbers.Length +
                          " no's in the array is: " + sum);
    }

    static void Main()
    {
        AddParams(56.87);
        AddParams(78, 12.35);
        AddParams(12.34, 56.32, 87.21);
        AddParams(10, 20, 30, 40, 50);
    }
}
