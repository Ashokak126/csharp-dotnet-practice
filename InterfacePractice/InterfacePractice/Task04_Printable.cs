//Question: Create an interface IPrintable with a method Print().
//Implement it in Student and Invoice classes. Store both objects in an IPrintable array and call Print() using a loop.
//Concept: Interface declaration, implementation and interface reference.


using System;

namespace InterfacePractice
{
    interface IPrintable
    {
        void Print();
    }

    class Student : IPrintable
    {
        public string Name;
        public int Marks;

        public Student(string name, int marks)
        {
            Name = name;
            Marks = marks;
        }

        public void Print()
        {
            Console.WriteLine($"Student: {Name}, Marks: {Marks}");
        }
    }

    class Invoice : IPrintable
    {
        public int InvoiceNo;
        public double Amount;

        public Invoice(int invoiceNo, double amount)
        {
            InvoiceNo = invoiceNo;
            Amount = amount;
        }

        public void Print()
        {
            Console.WriteLine($"Invoice No: {InvoiceNo}, Amount: {Amount}");
        }
    }

    class Task04_Printable
    {
        static void Main()
        {
            Console.Write("Student name: ");
            string name = Console.ReadLine();

            Console.Write("Student marks: ");
            int marks = Convert.ToInt32(Console.ReadLine());

            Console.Write("Invoice number: ");
            int invoiceNo = Convert.ToInt32(Console.ReadLine());

            Console.Write("Invoice amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            Student s = new Student(name, marks);
            Invoice i = new Invoice(invoiceNo, amount);

            IPrintable[] items = { s, i };

            foreach (IPrintable item in items)
            {
                item.Print();
            }
        }
    }
}

