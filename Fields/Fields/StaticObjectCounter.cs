using System;
class Counter
{
    public  static int count =0;

    public Counter()
    {
        count++;
        Console.WriteLine($"Objects created so far: {count}");
    }
    static void Main()
    {
        Counter c1 = new Counter();
        Counter c2 = new Counter();
        Counter c3 = new Counter();

        Console.WriteLine($"Total objects created: {Counter.count}");

    }


}