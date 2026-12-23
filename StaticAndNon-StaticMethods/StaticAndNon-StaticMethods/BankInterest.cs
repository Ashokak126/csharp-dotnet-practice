// Q. Create a class named BankAccount with a non-static variable for balance and a static variable for the interest rate, starting at 5 (percent) for every account.
// Write a non-static method to deposit money and a non-static method to display the balance with interest included (balance plus balance x rate / 100). Also write a static method that changes the interest rate for all accounts.
// In Main, create two accounts, deposit a different amount in each, display both balances, change the rate to 10 using the static method, and display both balances again.


using System;

class BankAccount
{
    public double balance;
    public static double rate = 5;

    public void Deposit(double amount)
    {
        balance += amount;
    }

    public void Display()
    {
        double total = balance + (balance * rate / 100);
        Console.WriteLine(total);
    }

    public static void ChangeRate(double newRate)
    {
        rate = newRate;
    }

    static void Main()
    {
        BankAccount b1 = new BankAccount();
        BankAccount b2 = new BankAccount();

        b1.Deposit(1000);
        b2.Deposit(2000);

        Console.WriteLine($"Interest rate {rate}%:");
        Console.Write("Account 1 balance: ");
        b1.Display();
        Console.Write("Account 2 balance: ");
        b2.Display();

        BankAccount.ChangeRate(10);

        Console.WriteLine($"Interest rate {rate}%:");
        Console.Write("Account 1 balance: ");
        b1.Display();
        Console.Write("Account 2 balance: ");
        b2.Display();
    }
}
