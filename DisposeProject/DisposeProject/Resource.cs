namespace DisposeProject
{
    class Resource : IDisposable
    {
         string name;

        public Resource(string name)
        {
            this.name = name;
            Console.WriteLine(name + " opened");
        }

        public void Dispose()
        {
        Console.WriteLine(name + " closed");
        }
    }

    class ResourceProgram
    {
        static void Main()
        {
            Console.Write("Enter resource name: ");
            string name = Console.ReadLine();
            Resource r = new Resource(name);
            Console.WriteLine("Working with " + name);
            r.Dispose();
           
        }
    }

}
