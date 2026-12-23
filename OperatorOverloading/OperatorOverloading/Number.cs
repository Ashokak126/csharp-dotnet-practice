
using System;

namespace OperatorOverloadingLab
{
    class Number
    {
        public int value;

        public Number(int value)
        {
            this.value = value;
        }

        public override string ToString()
        {
            return value.ToString();
        }

        // Addition operator
        public static Number operator +(Number a, Number b)
        {
            return new Number(a.value + b.value);
        }

        // Subtraction operator
        public static Number operator -(Number a, Number b)
        {
            return new Number(a.value - b.value);
        }

        // Equal operator
        public static bool operator ==(Number a, Number b)
        {
            return a.value == b.value;
        }

        // Not equal operator
        public static bool operator !=(Number a, Number b)
        {
            return a.value != b.value;
        }

        public override bool Equals(object obj)
        {
            if (obj is Number n)
            {
                return value == n.value;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return value.GetHashCode();
        }

        // Greater than operator
        public static bool operator >(Number a, Number b)
        {
            return a.value > b.value;
        }

        // Less than operator
        public static bool operator <(Number a, Number b)
        {
            return a.value < b.value;
        }
    }
}
