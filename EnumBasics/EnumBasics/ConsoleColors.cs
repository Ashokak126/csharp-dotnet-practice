namespace EnumBasics
{
    internal class ConsoleColors
    {
        static void Main()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Hello C#");

            Console.ResetColor();
            Console.WriteLine("Hello C#");

            Console.ReadLine();


        }
    }
}
