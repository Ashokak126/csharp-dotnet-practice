//Question: Create a Rectangle class with length and breadth.
//Use a parameterized constructor and copy constructor.
//Calculate and display the area of both objects.


using System;

class Rectangle
{
    public int length;
    public int breadth;

    // Parameterized Constructor
    public Rectangle(int l, int b)
    {
        length = l;
        breadth = b;
    }

    // Copy Constructor
    public Rectangle(Rectangle r)
    {
        length = r.length;
        breadth = r.breadth;
    }

    public int CalculateArea()
    {
        return length * breadth;
    }

    public void Display()
    {
        Console.WriteLine("Length  : " + length);
        Console.WriteLine("Breadth : " + breadth);
        Console.WriteLine("Area    : " + CalculateArea());
    }
}

class Test2
{
    static void Main()
    {
        Console.Write("Enter Length  : ");
        int l = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Breadth : ");
        int b = Convert.ToInt32(Console.ReadLine());

        Rectangle r1 = new Rectangle(l, b);

        Rectangle r2 = new Rectangle(r1);

        Console.WriteLine("\nRectangle r1");
        r1.Display();

        Console.WriteLine("\nRectangle r2 (copied from r1)");
        r2.Display();
    }
}
