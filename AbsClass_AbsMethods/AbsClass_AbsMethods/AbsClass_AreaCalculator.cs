//Question: Create an abstract class Shape with an abstract method CalculateArea().
//Create Circle and Rectangle classes that inherit Shape and implement the method. Ask the user to select a shape and enter its dimensions.
//Display the calculated area.

using System;
abstract class Shape
{
    public abstract double CalculateArea();
}
class Circle : Shape
{
    public double Radius;
    public Circle(double radius)
    {
        Radius = radius;

    }
    public override double CalculateArea()
    {
        return 3.14 * Radius * Radius;
    }

}
class Rectangle : Shape
{
    public double Length;
    public double Breadth;

    public Rectangle(double length, double breadth)
    {
        Length = length;
        Breadth = breadth;

    }
    public override double CalculateArea()
    {
        return Length * Breadth;
    }
}
class AreaCalculator()
{
    static void Main()
    {
        Console.WriteLine("Enter shape: ");
        string choice = Console.ReadLine();

        Shape s;

        if (choice.ToLower() == "circle")
        {
            Console.Write("Enter radius: ");
            double r = Convert.ToDouble(Console.ReadLine());

            s = new Circle(r);
            Console.WriteLine("Area of Cricket: " + s.CalculateArea();

        }
        else if (choice.ToLower() == "Rectangle")
        {
            Console.Write("Enter length: ");
            double l = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter width: ");
            double w = Convert.ToDouble(Console.ReadLine());

            s = new Rectangle(l, w);
            Console.WriteLine("Area of Rectangle: " + s.CalculateArea());
        }
        else
        {
            Console.WriteLine("Invalid shape!");
        }
    }




}