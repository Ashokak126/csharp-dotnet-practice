
using System;

namespace OOPSProject
{
    internal class Program
    {
        //  Non-value returning without parameters
        public void Test1()
        {
            int x = 5;

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{x} * {i} = {x * i}");
            }
        }

        //  Non-value returning with parameters
        public void Test2(int x, int ub)
        {
            for (int i = 1; i <= ub; i++)
            {
                Console.WriteLine($"{x} * {i} = {x * i}");
            }
        }

        //  Value returning without parameters
        public string Test3()
        {
            string str = "hello world";

            return str.ToUpper();
        }

        //  Value returning with parameters
        public string Test4(string str)
        {
            return str.ToUpper();
        }

        // Question 5: Add two numbers
        public void AddNumbers(int a, int b)
        {
            int sum = a + b;

            Console.WriteLine("Sum = " + sum);
        }

        //  Largest of two numbers
        public int Largest(int a, int b)
        {
            if (a > b)
            {
                return a;
            }
            else
            {
                return b;
            }
        }

        // Sum of first 10 numbers
        public int SumOfTen()
        {
            int sum = 0;

            for (int i = 1; i <= 10; i++)
            {
                sum = sum + i;
            }

            return sum;
        }

        //  Even or Odd
        public string CheckEvenOdd(int n)
        {
            if (n % 2 == 0)
            {
                return "Even";
            }
            else
            {
                return "Odd";
            }
        }

        // Factorial of a number
        public int Factorial(int n)
        {
            int fact = 1;

            for (int i = 1; i <= n; i++)
            {
                fact = fact * i;
            }

            return fact;
        }

        //  Four types of methods

        // Non-value returning without parameters
        public void DisplayString()
        {
            Console.WriteLine("hello world");
        }

        // Non-value returning with parameters
        public void DisplayMessage(string str)
        {
            Console.WriteLine(str);
        }

        // Value returning without parameters
        public string ConvertToUpper()
        {
            string str = "hello india";

            return str.ToUpper();
        }

        // Value returning with parameters
        public string ConvertToLower(string str)
        {
            return str.ToLower();
        }


        static void Main(string[] args)
        {
            Program obj = new Program();

            // Question 1
            Console.WriteLine("Question 1:");
            obj.Test1();

            // Question 2
            Console.WriteLine("\nQuestion 2:");
            obj.Test2(8, 15);

            // Question 3
            Console.WriteLine("\nQuestion 3:");
            string s1 = obj.Test3();
            Console.WriteLine(s1);

            // Question 4
            Console.WriteLine("\nQuestion 4:");
            string s2 = obj.Test4("hello india");
            Console.WriteLine(s2);

            // Question 5
            Console.WriteLine("\nQuestion 5:");
            obj.AddNumbers(10, 20);

            // Question 6
            Console.WriteLine("\nQuestion 6:");
            int largest = obj.Largest(45, 78);
            Console.WriteLine("Largest = " + largest);

            // Question 7
            Console.WriteLine("\nQuestion 7:");
            int sum = obj.SumOfTen();
            Console.WriteLine("Sum = " + sum);

            // Question 8
            Console.WriteLine("\nQuestion 8:");
            Console.WriteLine("12 is " + obj.CheckEvenOdd(12));
            Console.WriteLine("7 is " + obj.CheckEvenOdd(7));

            // Question 9
            Console.WriteLine("\nQuestion 9:");
            int fact = obj.Factorial(5);
            Console.WriteLine("Factorial of 5 = " + fact);

            // Question 10
            Console.WriteLine("\nQuestion 10:");

            obj.DisplayString();

            obj.DisplayMessage("Welcome to C# Methods");

            string upper = obj.ConvertToUpper();
            Console.WriteLine(upper);

            string lower = obj.ConvertToLower("HELLO ODISHA");
            Console.WriteLine(lower);
        }
    }
}
