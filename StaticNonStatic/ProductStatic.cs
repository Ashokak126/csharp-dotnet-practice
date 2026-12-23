using System;
class Product
{
    public static int TotalProducts = 0;
    public int ProductId;

    public Product(int id)
    {
        ProductId = id;
        TotalProducts++;

    }

}
class Question2
{
    public static void Run()
    {
        Product.TotalProducts=0;
        Console.WriteLine($"Total products before creating instances : {Product.TotalProducts}");
        Product p1 = new Product(101);
        Product p2 = new Product(102);
        Product p3 = new Product(103);
        

        Console.WriteLine($"Total Products after creating instances : {Product.TotalProducts}");

    }
}