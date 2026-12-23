//Create a class named Car with three fields: Model (string), Year (int) and IsElectric (bool).
//Define overloaded constructors for these cases: no values, only Model, Model and Year, and Model, Year and IsElectric.
//Add a Display method that prints all the fields.


using System;

class Car
{
    public string Model;
    public int Year;
    public bool IsElectric;

    // No parameters
    public Car()
    {
    }

    // Only Model
    public Car(string m)
    {
        Model = m;
    }

    // Model and Year
    public Car(string m, int y)
    {
        Model = m;
        Year = y;
    }

    // Model, Year and IsElectric
    public Car(string m, int y, bool electric)
    {
        Model = m;
        Year = y;
        IsElectric = electric;
    }

    public void Display()
    {
        Console.WriteLine("Model: " + Model +
                          ", Year: " + Year +
                          ", Electric: " + IsElectric);
    }
}

class TestCar
{
    static void Main()
    {
        Car c1 = new Car();
        c1.Display();

        Car c2 = new Car("Swift");
        c2.Display();

        Car c3 = new Car("Nexon", 2022);
        c3.Display();

        Car c4 = new Car("Tesla", 2024, true);
        c4.Display();
    }
}
