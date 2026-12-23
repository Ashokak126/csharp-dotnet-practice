using System;
class Circle
{
    public static double PI;
    public float Radius;
    public double Area;

}
class Question3
{
   public static void Run()
    {
        Circle.PI = 3.14;

        Circle c1 = new Circle();
        Circle c2 = new Circle();
        Circle c3 = new Circle();

        c1.Radius = 2;
        c2.Radius = 5;
        c3.Radius = 7;

        c1.Area = Circle.PI * c1.Radius * c1.Radius;
        c2.Area = Circle.PI * c2.Radius * c2.Radius;
        c3.Area = Circle.PI * c3.Radius * c3.Radius;

        Console.WriteLine($"Area of Circle 1 : {c1.Area}");
        Console.WriteLine($"Area of Circle 2 : {c2.Area}");
        Console.WriteLine($"Area of Circle 3 : {c3.Area}");


    }
}