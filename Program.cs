using System;
using System.Collections.Generic;

class Program
{
    public class Student
    {
        public string Name;
        public double Score;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        List<Student> ds = new List<Student>()
        {
            new Student { Name = "Truong Cong Minh Hai", Score = 8.5 },
            new Student { Name = "Nguyen Thi Nga", Score = 9.2 },
            new Student { Name = "Dao Thi Lan", Score = 7.8 }
        };

        Student max = ds[0];

        foreach (Student s in ds)
            if (s.Score > max.Score)
                max = s;

        Console.WriteLine("Sinh vien diem cao nhat:");
        Console.WriteLine("Ten: {0}\nDiem: {1}", max.Name, max.Score);

        Console.ReadLine();
    }
}