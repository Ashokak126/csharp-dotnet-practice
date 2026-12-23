using System;
class Jagged
{
    static void Main()
    {
        int[][] arr =
        {
            new int[] {1,3,5,7},
            new int[] {2,4,6},
            new int[] {2,5}
        };

        for(int i=0; i<arr.Length; i++)
        {
            for(int j=0; j<arr[i].Length; j++)
            {
                Console.Write(arr[i][j] + " ");
            }
            Console.WriteLine();
        }
    }
}
