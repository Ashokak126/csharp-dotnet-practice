//Create a class named Room with two fields: RoomNo (int) and IsAC (bool).
//Since the class has 2 fields, define 2 power 2 = 4 overloaded constructors to initialize the fields in every mix and match combination.
//Add a Display method that prints the room details.


using System;

class Room
{
    public int RoomNo;
    public bool IsAC;

    // No parameters
    public Room()
    {
    }

    // Only RoomNo
    public Room(int r)
    {
        RoomNo = r;
    }

    // Only IsAC
    public Room(bool ac)
    {
        IsAC = ac;
    }

    // Both RoomNo and IsAC
    public Room(int r, bool ac)
    {
        RoomNo = r;
        IsAC = ac;
    }

    public void Display()
    {
        Console.WriteLine("Room No: " + RoomNo +
                          ", AC: " + IsAC);
    }
}

class TestRoom
{
    static void Main()
    {
        Room r1 = new Room();
        r1.Display();

        Room r2 = new Room(201);
        r2.Display();

        Room r3 = new Room(true);
        r3.Display();

        Room r4 = new Room(201, true);
        r4.Display();
    }
}
