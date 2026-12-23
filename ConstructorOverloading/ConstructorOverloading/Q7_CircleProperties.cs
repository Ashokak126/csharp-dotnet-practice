//Create a class named Circle with two fields: Radius (double) and Color (string).
//Overload the constructors so that a circle can be created with no values, only Radius, only Color, or both Radius and Color.
//Add a method that displays the radius, the color and the area of the circle (use 3.14 for pi).


using System;

class Circle
{
    public double Radius;
    public string Color;

    // No parameters
    public Circle()
    {
    }

    // Only Radius
    public Circle(double r)
    {
        Radius = r;
    }

    // Only Color
    public Circle(string c)
    {
        Color = c;
    }

    // Both Radius and Color
    public Circle(double r, string c)
    {
        Radius = r;
        Color = c;
    }

    public void Display()
    {
        double area = 3.14 * Radius * Radius;

        Console.WriteLine("Radius: " + Radius +
                          ", Color: " + Color +
                          ", Area: " + area);
    }
}

class TestCircle
{
    static void Main()
    {
        Circle c1 = new Circle();
        c1.Display();

        Circle c2 = new Circle(2);
        c2.Display();

        Circle c3 = new Circle("Red");
        c3.Display();

        Circle c4 = new Circle(2, "Red");
        c4.Display();
    }
}
