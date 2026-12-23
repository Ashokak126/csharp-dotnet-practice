using System;
class Account
{
    public static int InterestRate;
    public int AccountNo;
    public int Balance;

}
class Question5
{
    public static void Run()
    {
        Account.InterestRate = 5;

        Account a1 = new Account();
        Account a2 = new Account();

        a1.AccountNo = 1001;
        a1.Balance = 20000;

        a2.AccountNo = 1002;
        a2.Balance = 35000;

        Console.WriteLine($"Interest Rate : {Account.InterestRate}");

        Console.WriteLine($"Account No : {a1.AccountNo}, Balance : {a1.Balance}");
        Console.WriteLine($"Account No : {a2.AccountNo}, Balance : {a2.Balance}");

        Account.InterestRate = 8;

        Console.WriteLine();

        Console.WriteLine($"Interest Rate : {Account.InterestRate}");

        Console.WriteLine($"Account No : {a1.AccountNo}, Balance : {a1.Balance}");
        Console.WriteLine($"Account No : {a2.AccountNo}, Balance : {a2.Balance}");


    }
}