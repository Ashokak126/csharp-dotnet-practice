//Task 4: Overload == and !=
//Aim: Compare two objects by their values.


using System;

namespace OperatorOverloadingLab
{
    class Task4_Equality
    {
        static void Main()
        {
            Number n1 = new Number(10);
            Number n2 = new Number(10);
            Number n3 = new Number(20);

            if (n1 == n2)
            {
                Console.WriteLine("Equal");
            }
            else
            {
                Console.WriteLine("Not Equal");
            }

            Console.WriteLine();

            if (n1 != n3)
            {
                Console.WriteLine("Not Equal");
            }
            else
            {
                Console.WriteLine("Equal");
            }
        }
    }
}
