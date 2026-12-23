//Task 7: Matrix Class
//Aim: Overload + and - on a 2 x 2 Matrix.


using System;

namespace OperatorOverloadingLab
{
    class Matrix
    {
        public int a, b, c, d;
       public Matrix(int a, int b, int c, int d)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            this.d = d;
        }
        public override string ToString()
        {
            return a + " " + b + "\n" + c + " " + d;
        }

        public static Matrix operator +(Matrix m1, Matrix m2)
        {
            return new Matrix(
                m1.a + m2.a,
                m1.b + m2.b,
                m1.c + m2.c,
                m1.d + m2.d
            );
        }

        public static Matrix operator -(Matrix m1, Matrix m2)
        {
            return new Matrix(
                m1.a - m2.a,
                m1.b - m2.b,
                m1.c - m2.c,
                m1.d - m2.d
            );
        }
    }

    class Task7_Matrix
    {
        static void Main()
        {
            Matrix m1 = new Matrix(1, 2, 3, 4);
            Matrix m2 = new Matrix(5, 6, 7, 8);

            Matrix sum = m1 + m2;
            Matrix difference = m2 - m1;

            Console.WriteLine("Sum:");
            Console.WriteLine(sum);

            Console.WriteLine();

            Console.WriteLine("Difference:");
            Console.WriteLine(difference);
        }
    }
}
