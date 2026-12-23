namespace EnumBasics
{
  enum Days
  {
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday
  }
    internal class Program
    {
        static void Main()
        {
            foreach (Days d in Enum.GetValues(typeof(Days)))
            {
                Console.WriteLine($"{(int)d} {d}");
            }
            Console.WriteLine($"Wednesday: {(int)Days.Wednesday}");
            Console.ReadLine();
        }
    }
}
