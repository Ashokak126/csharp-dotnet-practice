//Write a C# program to create a class Employee with an int member salary = 25000. Create an instance e1 and a reference e2 of the class, and show that a change made through the reference is visible through the instance and vice versa.


using System;
class Employee
{
    public int salary = 25000;
}
class Question5
{
 public static void Pun()
    {
        Employee e1 = new Employee();
        Employee e2 = e1;

        Console.WriteLine(e1.salary + " " + e2.salary);

        e2.salary = e2.salary + 5000;
        Console.WriteLine(e1.salary + " " + e2.salary);

        e1.salary = e1.salary - 10000;
        Console.WriteLine(e1.salary + " " + e2.salary);
    }
}
