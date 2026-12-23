namespace PrimaryConstructor
{
    internal class Product(int Id,string Name,double Price)
    {
        public int Id { get; set; } = Id;
        public string name { get; set; } = Name;
        public double price { get; set; } = Price;

        static void Main()
        {
            Product p = new Product(1, "Soap", 25.5);

            Console.WriteLine($"Id: {p.Id}");
            Console.WriteLine($"Name: {p.name}");
            Console.WriteLine($"Price: {p.price}");
        }

    }
   
}
