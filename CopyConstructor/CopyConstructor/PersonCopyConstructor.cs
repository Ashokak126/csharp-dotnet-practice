//Question: Create Address and Person classes. The Person class contains an Address object.
//Use a copy constructor to create a separate Address object for the copied Person.
//Change the copied person's city without affecting the original.


using System;

class Address
{
    public string city;
    public int pincode;

    // Parameterized Constructor
    public Address(string c, int p)
    {
        city = c;
        pincode = p;
    }

    // Copy Constructor
    public Address(Address a)
    {
        city = a.city;
        pincode = a.pincode;
    }
}

class Person
{
    public string name;
    public Address address;

    // Parameterized Constructor
    public Person(string n, Address a)
    {
        name = n;
        address = a;
    }

    // Copy Constructor
    public Person(Person p)
    {
        name = p.name;
        address = new Address(p.address);
    }

    public void ChangeCity(string newCity)
    {
        address.city = newCity;
    }

    public void Display()
    {
        Console.WriteLine("Name    : " + name);
        Console.WriteLine("City    : " + address.city);
        Console.WriteLine("Pincode : " + address.pincode);
    }
}

class Test3
{
    static void Main()
    {
        Console.Write("Enter Name    : ");
        string name = Console.ReadLine();

        Console.Write("Enter City    : ");
        string city = Console.ReadLine();

        Console.Write("Enter Pincode : ");
        int pincode = Convert.ToInt32(Console.ReadLine());

        Address a1 = new Address(city, pincode);

        Person p1 = new Person(name, a1);

        Person p2 = new Person(p1);

        Console.Write("Enter new city for copied person : ");
        string newCity = Console.ReadLine();

        p2.ChangeCity(newCity);

        Console.WriteLine("\nOriginal Person (p1)");
        p1.Display();

        Console.WriteLine("\nCopied Person (p2) after changing city");
        p2.Display();
    }
}
