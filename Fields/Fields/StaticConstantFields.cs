using System;
class Fields
{
    public static int y = 200;
    public const float pi = 3.14f;

    static void Main()
    {
        Console.WriteLine($"Static field y is: {y}");
        Console.WriteLine($"Constant field pi is: {pi}");

        y = 500;
        Console.WriteLine($"Modified static field y is: {y}");
    }

}
