using System;

class BoxingUnboxing
{
    static void Main()
    {
        // Boxing
        int i = 100;
        object obj = i;

        Console.WriteLine("Boxing: " + obj);

        // Unboxing
        int j = (int)obj;
        Console.WriteLine("Unboxing: " + j);
    }
}