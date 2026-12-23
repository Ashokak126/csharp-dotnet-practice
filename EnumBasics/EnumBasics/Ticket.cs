namespace EnumBasics
{
    enum PriorityLevel
    {
        Low,
        Medium,
        High
    }
    internal class Ticket
    {
        private PriorityLevel _priority = PriorityLevel.Low;
        public PriorityLevel Priority
        {
            get { return _priority; }
            set { _priority = value; }
        }
    
    static void Main()
        {
            Ticket t = new Ticket();

            Console.WriteLine($"Default Priority:  {t.Priority}");
            Console.Write("Enter priority number (0-2): ");
            int choice = int.Parse(Console.ReadLine());
            t.Priority = (PriorityLevel)choice;
            Console.WriteLine($"Updated Priority:  {t.Priority}");

            Console.ReadLine();
        }
    }
}
