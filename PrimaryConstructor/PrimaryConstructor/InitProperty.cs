namespace PrimaryConstructor
{
    internal class Employee
    {
        public int Id { get; init; }
        public string Name { get; init; }

        static void Main()
        {
            Employee e = new Employee
            {
                Id = 1,
                Name = "Meena"
            }; 
            Console.WriteLine($"Id: {e.Id}");
            Console.WriteLine($"Name: {e.Name}");
        }
    }
}
