
using System;

class Jagged3
{
    static void Main()
    {
        int n = Convert.ToInt32(Console.ReadLine());

        char[] arr = new char[n];

        int vowel = 0;
        int consonant = 0;

        Console.WriteLine("Enter the elements:");

        for (int i = 0; i < n; i++)
        {
            arr[i] = Convert.ToChar(Console.ReadLine());
        }

        for (int i = 0; i < n; i++)
        {
            char ch = char.ToLower(arr[i]);

            if (ch == 'a' || ch == 'e' || ch == 'i' ||
                ch == 'o' || ch == 'u')
            {
                vowel++;
            }
            else if (ch >= 'a' && ch <= 'z')
            {
                consonant++;
            }
        }

        Console.WriteLine("vowel count is " + vowel);
        Console.WriteLine("Consonant count is " + consonant);
    }
}
