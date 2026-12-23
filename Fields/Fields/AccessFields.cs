using System;
class Bank
{
    public const float interestRate = 7.5f;
    public static string bankName = "ABC Bank";
    public readonly int accNo;
    public int balance;
    public Bank(int a, int b)
    {
        accNo = a;
        balance = b;
    }
}
class Test
{
    static void Main()
    {
        Console.WriteLine($"Bank Name: {Bank.bankName}");
        Console.WriteLine($"Interest Rate: {Bank.interestRate}");

        Bank b1 = new Bank(1001, 5000);
        Bank b2 = new Bank(1002, 8000);

        Console.WriteLine($"Account No: {b1.accNo}, Balance: {b1.balance}");
        Console.WriteLine($"Account No: {b2.accNo}, Balance: {b2.balance}");
    }
}