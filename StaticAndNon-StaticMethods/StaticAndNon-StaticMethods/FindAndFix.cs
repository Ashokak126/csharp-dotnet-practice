//Q. A student wrote a Calculator class with a non-static method Add and a static method Sub, each taking two numbers.
//In Main, the student called Add using the class name and called Sub using an object of the class. First, explain in your own words why both calls are wrong.
//Then correct the program so that Add is called with an object and Sub is called with the class name.

using System;

class Calculator
{
    public void Add(int a, int b)
    {
        Console.WriteLine($"Sum: {a + b}");
    }

    public static void Sub(int a, int b)
    {
        Console.WriteLine($"Difference: {a - b}");
    }

    static void Main()
    {
        Calculator obj = new Calculator();

        obj.Add(20, 10);

        Calculator.Sub(20, 10);
    }
}
