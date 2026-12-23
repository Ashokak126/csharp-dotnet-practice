
using System;

class Jagged2
{
    static void Main()
    {
        int[][] arr = new int[3][];

        arr[0] = new int[4];
        arr[1] = new int[3];
        arr[2] = new int[2];

        int[][] values =
        {
            new int[] {22, 25, 27, 28},
            new int[] {12, 14, 16},
            new int[] {17, 18}
        };

        // Assign values using for loop
        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = 0; j < arr[i].Length; j++)
            {
                arr[i][j] = values[i][j];
            }
        }

        // Print values using foreach loop
        Console.WriteLine("Jagged Array Elements:");

        foreach (int[] row in arr)
        {
            foreach (int num in row)
            {
                Console.Write(num + " ");
            }

            Console.WriteLine();
        }
    }
}
