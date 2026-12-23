//Question: Create an interface IPayment with a method Pay(double amount).
//Implement it in CreditCardPayment, UpiPayment and CashPayment.
//Concept: Interface implementation and runtime polymorphism.


using System;

namespace InterfacePractice
{
    interface IPayment
    {
        void Pay(double amount);
    }

    class CreditCardPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Paid {amount} using Credit Card");
        }
    }

    class UpiPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Paid {amount} using UPI");
        }
    }

    class CashPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Paid {amount} using Cash");
        }
    }

    class Task05_Payment
    {
        static void Main()
        {
            Console.Write("Choose payment (1-Card 2-UPI 3-Cash): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            IPayment payment = null;

            switch (choice)
            {
                case 1:
                    payment = new CreditCardPayment(); 
                    break;

                case 2:
                    payment = new UpiPayment();
                    break;

                case 3:
                    payment = new CashPayment();
                    break;

                default:
                    Console.WriteLine("Invalid payment choice");
                    return;
            }

            payment.Pay(amount);
        }
    }
}
