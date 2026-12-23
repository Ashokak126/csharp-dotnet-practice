namespace DisposeProject
{
    class Resource3 : IDisposable
    {
        string name;
        public Resource3(string name)
        {
            this.name = name;
            Console.WriteLine(name + " opened");
        }

        public void Dispose()
        {
            Console.WriteLine(name + " closed");
        }
    }
    class ResourceProgram3
    {
        static void Main()
        {

            using (Resource3 r = new Resource3("First")) 
            {
                Console.WriteLine("Using First");
                


            }
            using (Resource3 r2 = new Resource3("Second")) 
            {
                Console.WriteLine("Using Second");
                
            }
        }
    }


}
