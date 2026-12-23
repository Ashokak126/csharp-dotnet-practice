namespace Publicproperty
{
    internal class Circle
    {
        public double Radius = 12.34;

    }
    class TestCircle
    {
        static void Main()
        {
            Circle c1=new Circle();
            Console.WriteLine($"Old Radius: {c1.Radius}");
            

            Console.WriteLine($"Enter New Radius:");
            double Radius =double.Parse(Console.ReadLine());
            c1.Radius= Radius;
            Console.WriteLine($"new Radius: {c1.Radius}");
        
            
        }
    }



       
}
