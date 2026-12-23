using System;

namespace Publicproperty
{
    internal class Customer
    {
        private string _state = "Karnataka";

        public string State
        {
            get
            {
                return _state;
            }
            private set
            {
                _state = value;
            }
        }

        public void ChangeState(string s)
        {
            State = s;
        }

        static void Main()
        {
            Customer c = new Customer();

            Console.WriteLine($"State: {c.State}");

            Console.Write("Enter new state: ");
            string s = Console.ReadLine();

            c.ChangeState(s);

            Console.WriteLine($"State: {c.State}");

            Console.ReadLine();
        }
    }
}