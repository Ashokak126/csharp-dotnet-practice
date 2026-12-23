//Task 3: Overload the - Operator
//Aim: Subtract two objects using the - operator.


using System;

namespace OperatorOverloadingLab
{
    class Task3_Subtraction
    {
        static void Main()
        {
            Number n1 = new Number(50);
            Number n2 = new Number(20);

            Number result = n1 - n2;

            Console.WriteLine(result);
        }
    }
}

