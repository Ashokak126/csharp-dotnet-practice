//Write a C# program to calculate the area and perimeter of a rectangle and return both values from a single method using a Tuple.

using System;

class RectangleTuple
{
    static (int area, int perimeter) GetAreaPerimeter(int length, int width)
    {
        int area = length * width;
        int perimeter = 2 * (length + width);

        return (area, perimeter);
    }

    static void Main()
    {
        var result = GetAreaPerimeter(10, 5);

        Console.WriteLine("Area: " + result.area);
        Console.WriteLine("Perimeter: " + result.perimeter);
    }
}
