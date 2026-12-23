//Task 5: Overload > and <
//Aim: Compare which object is bigger or smaller.


using System;

namespace OperatorOverloadingLab
{
    class Task5_Comparison
    {
        static void Main()
        {
            Number n1 = new Number(30);
            Number n2 = new Number(20);

            if (n1 > n2)
            {
                Console.WriteLine(n1 + " is greater");
            }
            else if (n1 < n2)
            {
                Console.WriteLine(n2 + " is greater");
            }
        }
    }
}

