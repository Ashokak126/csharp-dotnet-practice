//Create a class named Employee with three fields: EmpId (int), EmpName (string) and Salary (double).
//Define four overloaded constructors: one with no parameters, one that accepts only EmpId, one that accepts EmpId and EmpName, and one that accepts EmpId, EmpName and Salary. Remaining fields must keep their default values.
//Add a Display method.


using System;

class Employee
{
    public int EmpId;
    public string EmpName;
    public double Salary;

    // No parameters
    public Employee()
    {
    }

    // Only EmpId
    public Employee(int id)
    {
        EmpId = id;
    }

    // EmpId and EmpName
    public Employee(int id, string name)
    {
        EmpId = id;
        EmpName = name;
    }

    // EmpId, EmpName and Salary
    public Employee(int id, string name, double sal)
    {
        EmpId = id;
        EmpName = name;
        Salary = sal;
    }

    public void Display()
    {
        Console.WriteLine("Id: " + EmpId +
                          ", Name: " + EmpName +
                          ", Salary: " + Salary);
    }
}

class TestEmployee
{
    static void Main()
    {
        Employee e1 = new Employee();
        e1.Display();

        Employee e2 = new Employee(1);
        e2.Display();

        Employee e3 = new Employee(2, "Kiran");
        e3.Display();

        Employee e4 = new Employee(3, "Anil", 45000);
        e4.Display();
    }
}
