using System;

class AddNums
{
    static void Main()
    {
        

        Console.Write("Enter 1st number: ");
        string s1 = Console.ReadLine();
        double d1 = Convert.ToDouble(s1);

        Console.Write("Enter 2nd number: ");
        string s2 = Console.ReadLine();
        double d2 = double.Parse(s2);

        double d3 = d1 + d2;

        Console.WriteLine("Sum of " + d1 + " & " + d2 + " is: " + d3);

        Console.WriteLine("Sum of {0} & {1} is: {2}", d1, d2, d3);

        Console.WriteLine($"Sum of {d1} & {d2} is: {d3}");
    }
}