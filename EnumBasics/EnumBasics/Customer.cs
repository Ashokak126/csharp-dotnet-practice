using System;

namespace EnumBasics
{
    internal class Customer
    {
        private bool _status = false;
        private string _name = "John";
        
        public bool Status
        {
            get
            {
                return _status;
            }
            set
            {
                _status = value;
            }
        }

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (_status == true)
                {
                    _name = value;
                }
            }
        }

        static void Main()
        {
            Customer obj = new Customer();

            Console.WriteLine($"Customer Name: {obj.Name}");

            obj.Name += " Smith";

            Console.WriteLine($"Name when update failed: {obj.Name}");

            obj.Status = true;

            obj.Name += " Smith";

            Console.WriteLine($"Name when update succeeded: {obj.Name}");

            Console.ReadLine();
        }
    }
}