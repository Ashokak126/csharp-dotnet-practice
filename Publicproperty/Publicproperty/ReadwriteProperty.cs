namespace Publicproperty
{
    internal class ReadwriteProperty
    {
        string _name="John";
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        static void Main()
        {
            ReadwriteProperty r1=new ReadwriteProperty();
            Console.WriteLine($"Name before: {r1.Name}");
            Console.WriteLine("Enter a new name:");
            string Name=Console.ReadLine();
            r1.Name=Name;
            Console.WriteLine($"Name after: {r1.Name}");
        }

    }
}
 