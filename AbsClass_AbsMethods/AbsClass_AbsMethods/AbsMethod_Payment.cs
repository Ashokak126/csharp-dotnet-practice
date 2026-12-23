//Question: Create an abstract class Payment with an abstract method MakePayment(decimal amount).
//Create CashPayment and CardPayment classes. Each class should display a suitable payment confirmation.


using System;

abstract class Payment
{
    public abstract void MakePayment(decimal amount);
}

class CashPayment : Payment
{
    public override void MakePayment(decimal amount)
    {
        Console.WriteLine("Payment of Rs. " + amount + " completed using Cash.");
    }
}

class CardPayment : Payment
{
    public override void MakePayment(decimal amount)
    {
        Console.WriteLine("Payment of Rs. " + amount + " completed using Card.");
    }
}

class TestPayment
{
    static void Main()
    {
        Console.Write("Enter payment type (Cash/Card): ");
        string choice = Console.ReadLine();

        Console.Write("Enter amount: ");
        decimal amount = Convert.ToDecimal(Console.ReadLine());

        Payment p;

        if (choice.ToLower() == "cash")
        {
            p = new CashPayment();
            p.MakePayment(amount);
        }
        else if (choice.ToLower() == "card")
        {
            p = new CardPayment();
            p.MakePayment(amount);
        }
        else
        {
            Console.WriteLine("Invalid payment type!");
        }
    }
}
