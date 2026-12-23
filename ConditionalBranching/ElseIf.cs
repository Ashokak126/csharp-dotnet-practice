using System;

class ElseIf
{
    static void Main()
    {
        int marks = 75;

        if (marks >= 90)
        {
            Console.WriteLine("Grade A");
        }
        else if (marks >= 60)
        {
            Console.WriteLine("Grade B");
        }
        else if (marks >= 40)
        {
            Console.WriteLine("Grade C");
        }
        else
        {
            Console.WriteLine("Fail");
        }
    }
}