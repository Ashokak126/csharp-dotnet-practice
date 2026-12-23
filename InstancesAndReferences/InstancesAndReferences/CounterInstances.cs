//Write a C# program to create a class Counter with an int member count = 0 and a method Increment() that increases count by 1. Test it using two instances and one reference.


using System;
class Counter
{
    public int count = 0;
    public void Increment()
    {
        count++;
    }
}
class Question7
{
   public static void Pun()
    {
        Counter c1 = new Counter();
        Counter c2 = new Counter();

        Counter c3 = c1;

        c1.Increment();
        c1.Increment();

        c2.Increment();

        c3.Increment();

        Console.WriteLine(c1.count + " " + c2.count + " " + c3.count);
    }
}
