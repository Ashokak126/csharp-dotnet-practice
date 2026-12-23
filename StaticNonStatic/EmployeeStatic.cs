using System;
class Employee
{
   public static string CompanyName;
   public int EmpId;
   public string EmpName;
}
class Question1
{
    public static void Run()
    {
        Employee.CompanyName = "NareshIT";

        Employee e1 = new Employee();
        Employee e2 = new Employee();

        
        e1.EmpId = 101;
        e1.EmpName = "Ravi";

        e2.EmpId = 102;
        e2.EmpName = "sita";

        Console.WriteLine($"Company Name: {Employee.CompanyName}");
        Console.WriteLine($"Emplppyee Id: {e1.EmpId}");
        Console.WriteLine($"Employee name: {e1.EmpName}");

        Console.WriteLine();

        Console.WriteLine($"Company Name: {Employee.CompanyName}");
        Console.WriteLine($"Emplppyee Id: {e2.EmpId}");
        Console.WriteLine($"Employee name: {e2.EmpName}");


    }
}
