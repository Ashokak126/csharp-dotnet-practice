//Question: Create an abstract class Employee with an abstract method CalculateSalary().
//Create PermanentEmployee and ContractEmployee classes. Permanent salary = basic salary + allowance.
//Contract salary = hours worked × hourly rate.


using System;

abstract class Employee
{
    public abstract double CalculateSalary();
}

class PermanentEmployee : Employee
{
    public double BasicSalary;
    public double Allowance;

    public PermanentEmployee(double basic, double allowance)
    {
        BasicSalary = basic;
        Allowance = allowance;
    }

    public override double CalculateSalary()
    {
        return BasicSalary + Allowance;
    }
}

class ContractEmployee : Employee
{
    public double HoursWorked;
    public double HourlyRate;

    public ContractEmployee(double hours, double rate)
    {
        HoursWorked = hours;
        HourlyRate = rate;
    }

    public override double CalculateSalary()
    {
        return HoursWorked * HourlyRate;
    }
}

class TestEmployeeSalary
{
    static void Main()
    {
        Console.Write("Enter employee type (Permanent/Contract): ");
        string choice = Console.ReadLine();

        Employee emp;

        if (choice.ToLower() == "permanent")
        {
            Console.Write("Enter basic salary: ");
            double basic = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter allowance: ");
            double allowance = Convert.ToDouble(Console.ReadLine());

            emp = new PermanentEmployee(basic, allowance);
        }
        else if (choice.ToLower() == "contract")
        {
            Console.Write("Enter hours worked: ");
            double hours = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter hourly rate: ");
            double rate = Convert.ToDouble(Console.ReadLine());

            emp = new ContractEmployee(hours, rate);
        }
        else
        {
            Console.WriteLine("Invalid employee type!");
            return;
        }

        Console.WriteLine("Employee Salary: " + emp.CalculateSalary());
    }
}
