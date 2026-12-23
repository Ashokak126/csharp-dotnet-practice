namespace EnumBasics
{
    internal class Student 
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Class { get; set;}
        
        static void Main()
        {
            Student s = new Student
            {
                Id = 101,
                Name = "Raju",
                Class = 10
            };
            Console.WriteLine($"Id: {s.Id}, \nName: {s.Name}, \nClass: {s.Class}");


        }


    }
}
