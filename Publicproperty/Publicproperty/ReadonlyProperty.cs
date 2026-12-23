namespace Publicproperty
{
    internal class ReadonlyProperty
    {
        int _rollNo;
        public int RollNo
        {
           
            get { return _rollNo; }
        }
        static void Main()
        {
            ReadonlyProperty r1 = new ReadonlyProperty();
            Console.WriteLine("Enter roll number:");
            int rollNo = int.Parse(Console.ReadLine());
            r1._rollNo = rollNo;
            Console.WriteLine($"Roll No: {r1.RollNo}");
        }
    }
}
