//Question:Create an abstract class Vehicle with an abstract method Start().
//Create Car and Bike classes and implement Start() with a different message for each vehicle.


using System;

abstract class Vehicle
{
    public abstract void Start();
}

class Car : Vehicle
{
    public override void Start()
    {
        Console.WriteLine("Car started using key ignition.");
    }
}

class Bike : Vehicle
{
    public override void Start()
    {
        Console.WriteLine("Bike started using self-start.");
    }
}

class TestVehicleStart
{
    static void Main()
    {
        Console.Write("Choose vehicle (Car/Bike): ");
        string choice = Console.ReadLine();

        Vehicle v;

        if (choice.ToLower() == "car")
        {
            v = new Car();
            v.Start();
        }
        else if (choice.ToLower() == "bike")
        {
            v = new Bike();
            v.Start();
        }
        else
        {
            Console.WriteLine("Invalid vehicle!");
        }
    }
}
