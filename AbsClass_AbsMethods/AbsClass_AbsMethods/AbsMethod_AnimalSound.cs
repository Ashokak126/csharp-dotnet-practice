//Question: Create an abstract class Animal with an abstract method MakeSound().
//Create Dog, Cat and Cow classes. Ask the user to enter an animal name and call the corresponding method.


using System;

abstract class Animal
{
    public abstract void MakeSound();
}

class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Dog says: Woof Woof");
    }
}

class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Cat says: Meow Meow");
    }
}

class Cow : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Cow says: Moo Moo");
    }
}

class TestAnimalSound
{
    static void Main()
    {
        Console.Write("Enter animal (Dog/Cat/Cow): ");
        string choice = Console.ReadLine();

        Animal a;

        if (choice.ToLower() == "dog")
        {
            a = new Dog();
            a.MakeSound();
        }
        else if (choice.ToLower() == "cat")
        {
            a = new Cat();
            a.MakeSound();
        }
        else if (choice.ToLower() == "cow")
        {
            a = new Cow();
            a.MakeSound();
        }
        else
        {
            Console.WriteLine("Invalid animal!");
        }
    }
}
