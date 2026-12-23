namespace DisposeProject
{
   
    class Demo : IDisposable
    {
        public void Dispose()
        {
            Console.WriteLine("Dispose called");
        }
    }

    class Program
    {
        static void Main()
        {
            Demo d = new Demo();
            Console.WriteLine("Object created");
            d.Dispose();
        }
    }


}
