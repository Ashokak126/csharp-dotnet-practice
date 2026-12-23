//Q. Write a C# console application to demonstrate that a parent class reference can be initialized by using a child class instance. Both the parent reference and the child instance point to the same memory,
//but through the parent reference only the parent's members can be called.

using System;
class Account
{
    public void Deposit()
    {
        Console.WriteLine("Amount deposited");
    }
    public void Withdraw()
    {
        Console.WriteLine("Amount withdrawn");
    }
}
class SavingsAccount : Account
{
    public void AddInterest()
    {
        Console.WriteLine("Interest added");
    }
    static void Main()
    {
        SavingsAccount sa = new SavingsAccount();

        // Parent reference using child object
        Account acc = sa;

        acc.Deposit();
        acc.Withdraw();

        // acc.AddInterest();
        // Not allowed because acc is a parent class reference.

        sa.AddInterest();
    }
}
