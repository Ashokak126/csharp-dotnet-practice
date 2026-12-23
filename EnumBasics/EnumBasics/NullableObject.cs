namespace EnumBasics
{
   internal class Student2
    {
        public int? Id { get; set; }

        public string? Name { get; set; }

        public int? Class { get; set; }

        public float? Marks { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}\nName: {Name}\nClass: {Class}\nMarks: {Marks}";
        }

        static void Main()
        {
            Student2 s1 = new Student2
            {
                Id = 101,
                Name = "Raju",
                Class = 10,
                Marks = 575
            };

            Student2 s2 = new Student2
            {
                Id = 102,
                Name = "Vijay"
            };

            Console.WriteLine(s1);

            Console.WriteLine();

            Console.WriteLine(s2);

            Console.ReadLine();
        }
    }
}
