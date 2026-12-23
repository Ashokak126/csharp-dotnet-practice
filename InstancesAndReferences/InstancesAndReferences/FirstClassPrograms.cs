
using System;

class First
{
    public int x = 100;
}

// Question 1
//Write a C# program to create a class First with an int member x = 100. Create two instances f1 and f2 of the class and display the value of x using both instances.
class Question1
{
    public static void Pun()
    {
        First f1 = new First();
        First f2 = new First();

        Console.WriteLine(f1.x + " " + f2.x);
    }
}

// Question 2
//Using the class First (with x = 100), create two instances f1 and f2 and write a program to prove that instances are unique, i.e., a change made through one instance does not affect the other.
class Question2
{
    public static void Run()
    {
        First f1 = new First();
        First f2 = new First();

        Console.WriteLine(f1.x + " " + f2.x);

        f1.x = 200;
        Console.WriteLine(f1.x + " " + f2.x);

        f2.x = 300;
        Console.WriteLine(f1.x + " " + f2.x);
    }
}

// Question 4
//Write a C# program to create a reference of the class First (x = 100) using an existing instance, and prove that the instance and the reference share the same memory.
class Question4
{
    public static void Run()
    {
        First f1 = new First();
        First f2 = f1;

        Console.WriteLine(f1.x + " " + f2.x);

        f1.x = 200;
        Console.WriteLine(f1.x + " " + f2.x);

        f2.x = 300;
        Console.WriteLine(f1.x + " " + f2.x);
    }
}

// Question 6
//Write a C# program to demonstrate what happens when null is assigned to an instance while a reference is still pointing to the same memory.
class Question6
{
    public static void Run()
    {
        First f1 = new First();
        First f2 = f1;

        f1 = null;

        Console.WriteLine(f2.x);

        try
        {
            Console.WriteLine(f1.x);
        }
        catch
        {
            Console.WriteLine("f1 cannot access memory");
        }
    }
}

// Question 8
//Write a C# program to check whether two class copies point to the same memory or not, using the Object.ReferenceEquals() method.
class Question8
{
    public static void Run()
    {
        First f1 = new First();
        First f2 = new First();

        First f3 = f1;

        Console.WriteLine(Object.ReferenceEquals(f1, f2));
        Console.WriteLine(Object.ReferenceEquals(f1, f3));
    }
}

// Question 9
//Write a C# program to demonstrate the difference between a variable of a class and an instance of a class.
class Question9
{
    public static void Run()
    {
        First f;

        f = null;
        Console.WriteLine(f == null);

        f = new First();
        Console.WriteLine(f == null);

        Console.WriteLine(f.x);
    }
}

// Question 10
//Write a C# program to pass an instance of a class as a parameter to a method and observe the effect on the original instance.
class Question10
{
    static void Change(First obj)
    {
        obj.x = 500;
    }

    public static void Run()
    {
        First f1 = new First();
        First f2 = f1;

        Console.WriteLine(f1.x);

        Change(f1);

        Console.WriteLine(f1.x + " " + f2.x);
    }
}
