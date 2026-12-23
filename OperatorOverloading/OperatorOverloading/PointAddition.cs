//Task 6: Point Class with Two Values
//Aim: Use the + operator on a class that has two variables.


using System;

namespace OperatorOverloadingLab
{
    class Point
    {
        public int x;
        public int y;

        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public override string ToString()
        {
            return "(" + x + ", " + y + ")";
        }

        public static Point operator +(Point p1, Point p2)
        {
            return new Point(p1.x + p2.x, p1.y + p2.y);
        }
    }

    class Task6_PointAddition
    {
        static void Main()
        {
            Point p1 = new Point(2, 3);
            Point p2 = new Point(4, 5);

            Point result = p1 + p2;

            Console.WriteLine(result);
        }
    }
}

