//Create a class named Time with three int fields: Hours, Minutes and Seconds.
//Overload the constructors so that a Time object can be created with no values, with only Hours, with Hours and Minutes, or with Hours, Minutes and Seconds.
//Add a Display method that prints the time in hh:mm:ss format.


using System;

class Time
{
    public int Hours;
    public int Minutes;
    public int Seconds;

    // No parameters
    public Time()
    {
    }

    // Only Hours
    public Time(int h)
    {
        Hours = h;
    }

    // Hours and Minutes
    public Time(int h, int m)
    {
        Hours = h;
        Minutes = m;
    }

    // Hours, Minutes and Seconds
    public Time(int h, int m, int s)
    {
        Hours = h;
        Minutes = m;
        Seconds = s;
    }

    public void Display()
    {
        Console.WriteLine("{0:D2}:{1:D2}:{2:D2}",
                          Hours, Minutes, Seconds);
    }
}

class TestTime
{
    static void Main()
    {
        Time t1 = new Time();
        t1.Display();

        Time t2 = new Time(10);
        t2.Display();

        Time t3 = new Time(10, 30);
        t3.Display();

        Time t4 = new Time(10, 30, 45);
        t4.Display();
    }
}
