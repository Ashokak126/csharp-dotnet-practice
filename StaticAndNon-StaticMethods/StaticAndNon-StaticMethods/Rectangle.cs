// Q.Create a class named Rectangle with two non-static variables, length and width, and one static variable that stores the number of sides (4).
//Write a static method that creates an object of the class, reads the length and width from the keyboard into that object, and calculates and displays the area. Also write a non-static method that displays the number of sides.
//Call both methods from Main.

using System;

class Rectangle
{
    public int length;
    public int width;

    public static int sides = 4;

    static void CalArea()
    {
        Rectangle obj = new Rectangle();

        Console.Write("Enter length: ");
        obj.length = int.Parse(Console.ReadLine());

        Console.Write("Enter width: ");
        obj.width = int.Parse(Console.ReadLine());

        int area = obj.length * obj.width;

        Console.WriteLine($"Area of Rectangle: {area}");
    }

    public void Sides()
    {
        Console.WriteLine($"Number of sides: {sides}");
    }

    static void Main(string[] args)
    {
        CalArea();

        Rectangle obj = new Rectangle();
        obj.Sides();
    }
}