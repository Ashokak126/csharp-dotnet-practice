using System;
namespace DisposeProject
{
    class Resource2
    {
        string name;
        public Resource2(string name)
        {
            this.name = name;
            Console.WriteLine(name + " opened");
        }

        public void Dispose()
        {
            Console.WriteLine(name + " closed");
        }
    }
    class ResourceProgram2
    {
        static void Main()
        {
            Console.Write("Enter resource name: ");
            string name = Console.ReadLine();
            //using Resource2 r = new Resource2(name);
            //{
            //    Console.WriteLine("Working with " + name);
            //}
        }
    }


}
