//Write a C# program to find the largest number from a list of values passed to a method using the params keyword.

using System;

class LargestDemo
{
    static void FindLargest(params int[] numbers)
    {
        int largest = numbers[0];

        foreach (int n in numbers)
        {
            if (n > largest)
            {
                largest = n;
            }
        }

        Console.WriteLine("Largest number is: " + largest);
    }

    static void Main()
    {
        FindLargest(15, 42, 8);

        FindLargest(100, 250, 75, 310, 90);
    }
}
