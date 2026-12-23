//Create a class named Rectangle with two fields: Length and Width (both double).
//Overload the constructors as follows: the parameter-less constructor sets both Length and Width to 1; a constructor with one parameter treats the rectangle as a square (Length and Width get the same given value); a constructor with two parameters sets Length and Width to the given values.
//Add a method CalculateArea that returns the area, and display it from Main.


using System;

class Rectangle
{
    public double Length;
    public double Width;

    // No parameters
    public Rectangle()
    {
        Length = 1;
        Width = 1;
    }

    // One parameter: Square
    public Rectangle(double side)
    {
        Length = side;
        Width = side;
    }

    // Two parameters
    public Rectangle(double l, double w)
    {
        Length = l;
        Width = w;
    }

    public double CalculateArea()
    {
        return Length * Width;
    }
}

class TestRectangle
{
    static void Main()
    {
        Rectangle r1 = new Rectangle();
        Console.WriteLine("Area is: " + r1.CalculateArea());

        Rectangle r2 = new Rectangle(5);
        Console.WriteLine("Area is: " + r2.CalculateArea());

        Rectangle r3 = new Rectangle(4, 6);
        Console.WriteLine("Area is: " + r3.CalculateArea());
    }
}
