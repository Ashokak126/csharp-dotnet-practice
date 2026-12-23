using System;
class Student
{
    public static string CollegeName = "ABC College";
    public int StudentId;
    public string StudentName;



    public Student(int id, string name)
    {
         StudentId = id ;
         StudentName = name ; 
    }
}
    class Question4
    {
        public static void Run()
        {
            
            Console.WriteLine($"College Name : {Student.CollegeName}");

            Student s1 = new Student(1, "Ashu");
            Student s2 = new Student(2, "Happy");
            Console.WriteLine();

            Console.WriteLine($"Student Id : {s1.StudentId}");
            Console.WriteLine($"Student Name : {s1.StudentName}");
            Console.WriteLine($"Colllege Name : {Student.CollegeName}");


            Console.WriteLine($"Student Id : {s2.StudentId}");
            Console.WriteLine($"Student Name : {s2.StudentName}");
            Console.WriteLine($"Colllege Name : {Student.CollegeName}");

    }
        }
    


  

