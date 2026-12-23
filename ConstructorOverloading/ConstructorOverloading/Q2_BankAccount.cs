//Create a class named Account with two fields: AccountNo (int) and Balance (double).
//Overload the constructors so that an account can be created with no values, with only AccountNo, with only Balance, or with both.
//Add a Display method to print the account details.


using System;

class Account
{
    public int AccountNo;
    public double Balance;

    // No parameters
    public Account()
    {
    }

    // Only AccountNo
    public Account(int a)
    {
        AccountNo = a;
    }

    // Only Balance
    public Account(double b)
    {
        Balance = b;
    }

    // Both AccountNo and Balance
    public Account(int a, double b)
    {
        AccountNo = a;
        Balance = b;
    }

    public void Display()
    {
        Console.WriteLine("Account No: " + AccountNo +
                          ", Balance: " + Balance);
    }
}

class TestAccount
{
    static void Main()
    {
        Account a1 = new Account();
        a1.Display();

        Account a2 = new Account(5001);
        a2.Display();

        Account a3 = new Account(25000.50);
        a3.Display();

        Account a4 = new Account(5001, 25000.50);
        a4.Display();
    }
}
