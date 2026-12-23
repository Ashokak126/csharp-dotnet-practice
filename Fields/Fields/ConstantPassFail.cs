using System;
class Result
{
    public const int passMarks = 35;
    
    static void Main()
    {
        int marks = 72;
        Console.WriteLine($"Marks: {marks}");
        Console.WriteLine($"Pass Marks: {passMarks}");

        if(marks>=passMarks)
        {
            Console.WriteLine("Result: Pass");
        }
        else
        {
            Console.WriteLine("Result: Fail");
        }
    }
}