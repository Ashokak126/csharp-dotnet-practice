//Q. Write a C# program to work with a static class.
//Create a static class named MathHelper and a separate class named Program that contains the Main method.

using System;
 static class MathHelper
{
    static MathHelper()
    {
        Console.WriteLine("Static constuctor of MathHelper is called.");
    }
    static int Square(int n)
    {
        
        return n*n;
    }
    static int Cube(int n)
    {
        return n * n * n;
    }
    static void Main()
    {
        Console.WriteLine("Main method is called.");
        int number = 5;

        MathHelper.Square(number);
        MathHelper.Cube(number);

        Console.WriteLine($"Square of {number} = {MathHelper.Square(number)}");
        Console.WriteLine($"Cube of {number} = {MathHelper.Cube(number)}");

    }
       
}