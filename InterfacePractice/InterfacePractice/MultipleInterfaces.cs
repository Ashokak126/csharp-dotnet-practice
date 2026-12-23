//Question: Create two interfaces, IFlyable and ISwimmable. Duck implements both, whereas Fish implements only ISwimmable.
//Concept: Implementing more than one interface in a single class.


using System;

namespace InterfacePractice
{
    interface IFlyable
    {
        void Fly();
    }

    interface ISwimmable
    {
        void Swim();
    }
    class Duck : IFlyable, ISwimmable
    {
        public void Fly()
        {
            Console.WriteLine("Duck is flying");
        }

        public void Swim()
        {
            Console.WriteLine("Duck is swimming");
        }
    }
    class Fish : ISwimmable
    {
        public void Swim()
        {
            Console.WriteLine("Fish is swimming");
        }
    }

    class Task06_MultipleInterfaces
    {
        static void Main()
        {
            Duck d = new Duck();
            Fish f = new Fish();

            d.Fly();
            d.Swim();

            f.Swim();
        }
    }
}
