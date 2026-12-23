//Q. Create a class Person with properties Id, Name, Address, Phone and a method Display(). Create one object and display its details.


using System;
class Person
{
    // Fields
    public int Id;
    public string Name;
    public string Address;
    public string Phone;
    public void Display()
    {
        Console.WriteLine("===== PERSON DETAILS =====");

        Console.WriteLine($"Id      : {Id}");
        Console.WriteLine($"Name    : {Name}");
        Console.WriteLine($"Address : {Address}");
        Console.WriteLine($"Phone   : {Phone}");
    }
    static void Main()
    {
        Person p = new Person();

        p.Id = 101;
        p.Name = "Ravi Kumar";
        p.Address = "Hyderabad";
        p.Phone = "9876543210";

        p.Display();
    }
}
