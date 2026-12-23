using System;
class AllFields
{
    public int x;
    public static int y = 200;
    public const float pi = 3.14f;
    public readonly  bool flag;

    public AllFields(int x, bool flag)
    {
        this.x = x;
        this.flag = flag;
    }
    static void Main()
    {
        Console.WriteLine($"Static field y is: {y}");
        Console.WriteLine($"Constant field pi is: {pi}");

        y = 500;

        Console.WriteLine($"Modified static field y is: {y}");

        Console.WriteLine("--------------------------------------------------");

        AllFields s1 = new AllFields(50, true);
        AllFields s2 = new AllFields(150, false);

        Console.WriteLine($"Non-Static Fields: {s1.x} {s2.x}");
        Console.WriteLine($"ReadOnly Fields: {s1.flag} {s2.flag}");

        s1.x = 100;
        s2.x = 300;

        Console.WriteLine($"Modified Non-Static Fields: {s1.x} {s2.x}");

        // pi = 5.5f;
        // s1.flag = false;
        // s2.flag = true;
    }


}