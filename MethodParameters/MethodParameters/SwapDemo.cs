//Write a C# program to swap two integer numbers using the ref keyword.

using System;

class SwapDemo
{
    static void Swap(ref int a, ref int b)
    {
        int temp = a;

        a = b;
        b = temp;
    }

    static void Main()
    {
        int a = 10;
        int b = 20;

        Console.WriteLine("Before Swap: a = " + a + ", b = " + b);

        Swap(ref a, ref b);

        Console.WriteLine("After Swap: a = " + a + ", b = " + b);
    }
}
