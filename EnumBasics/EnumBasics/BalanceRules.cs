namespace EnumBasics
{
    internal class BalanceRules
        {
            private bool _status = false;
            private int _balance = 5000;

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

            public int Balance
            {
                get
                {
                    if (_status == true)
                    {
                        return _balance;
                    }
                    else
                    {
                        return 0;
                    }
                }
                set
                {
                    if (_status == true && value >= 500)
                    {
                        _balance = value;
                    }
                }
            }

            static void Main()
            {
                BalanceRules obj = new BalanceRules();

                Console.WriteLine($"Balance when status is in-active: {obj.Balance}");

                obj.Status = true;

                Console.WriteLine($"Balance when status is active: {obj.Balance}");

                obj.Balance -= 4600;

                Console.WriteLine($"Balance when transaction failed: {obj.Balance}");

                obj.Balance -= 4500;

                Console.WriteLine($"Balance when transaction succeeded: {obj.Balance}");

                Console.ReadLine();
            }
        }
    }
