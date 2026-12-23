//Q. Write a C# console application to prove that a child class can access the members of its parent class,
//but a parent class instance can never access the members that are defined only in the child class.

using System;
class Animal
{
    public void Eat()
    {
        Console.WriteLine("Animal is eating");
    }
}
class Dog:Animal
{
   public void Bark()
    {
        Console.WriteLine("Dog is barking");
    }
    static void Main()
    {
        Dog d1 = new Dog();

        d1.Eat();
        d1.Bark();  

        Animal a1 = new Animal();

        a1.Eat();
      //  a1.Bark();   cant possible/accessible as parent class can not inherit the members of child class.

    }
       

}
