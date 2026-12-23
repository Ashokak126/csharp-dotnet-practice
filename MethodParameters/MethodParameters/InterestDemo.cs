//Write a C# program to calculate simple interest using a method that has optional parameters.

using System;

class InterestDemo
{
    static void CalculateInterest(double principal, int years = 1, double rate = 5)
    {
        double interest = (principal * years * rate) / 100;

        Console.WriteLine("Simple Interest: " + interest);
    }

    static void Main()
    {
        CalculateInterest(1000);

        CalculateInterest(1000, 2);

        CalculateInterest(1000, 2, 10);

        CalculateInterest(1000, rate: 8);
    }
}
