using System;
class Product
{
    public const string company = "ABC Traders";
    public static int totalProducts = 0;

    public readonly int productId;
    public int price;

    public Product(int id, int p)
    {
        productId = id;
        price = p;

        totalProducts++;
    }

    static void Main()
    {
        Product p1 = new Product(1, 500);
        Product p2 = new Product(2, 750);
        Product p3 = new Product(3, 900);

        Console.WriteLine($"Company: {Product.company}");

        Console.WriteLine($"Product Id: {p1.productId}, Price: {p1.price}");
        Console.WriteLine($"Product Id: {p2.productId}, Price: {p2.price}");
        Console.WriteLine($"Product Id: {p3.productId}, Price: {p3.price}");

        Console.WriteLine($"Total Products: {Product.totalProducts}");

        p1.price = 600;
        p2.price = 800;
        p3.price = 950;

        Console.WriteLine("After price update");

        Console.WriteLine($"Product Id: {p1.productId}, Price: {p1.price}");
        Console.WriteLine($"Product Id: {p2.productId}, Price: {p2.price}");
        Console.WriteLine($"Product Id: {p3.productId}, Price: {p3.price}");
    }
}