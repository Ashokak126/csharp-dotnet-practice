//Write a C# program to find the smallest and the largest of three numbers using a Tuple.

using System;

class TupleDemo
{
    static (int smallest, int largest) GetMinMax(int a, int b, int c)
    {
        int smallest = Math.Min(a, Math.Min(b, c));
        int largest = Math.Max(a, Math.Max(b, c));

        return (smallest, largest);
    }

    static void Main()
    {
        var result = GetMinMax(45, 12, 78);

        Console.WriteLine("Smallest Number: " + result.smallest);
        Console.WriteLine("Largest Number: " + result.largest);
    }
}
