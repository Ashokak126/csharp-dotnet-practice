//Q. Write a C# console application to demonstrate inheritance between a parent class Vehicle and a child class Car.
//Show that when an object of the child class is created, the parent class constructor is executed first and then the child class constructor.

using System;
class Vehicle
{
    public  Vehicle()
    {
        Console.WriteLine("Vehicle constructor is called.");
    }
    public void Start()
    {
        Console.WriteLine("Vehicle started.");
    }
    public void Stop()
    {
        Console.WriteLine("Vehicle stopped.");
    }
}
class Car:Vehicle
{
    public Car()
    {
        Console.WriteLine("car constructor is callefd.");
    }
    public void Drive()
    {
        Console.WriteLine("Car is driving");
    }
    public void Park()
    {
        Console.WriteLine("Car is parked");
    }
    static void Main()
    {
        Car c1 = new Car();

        c1.Start();
        c1.Stop();
        c1.Drive();
        c1.Park();
    }
}