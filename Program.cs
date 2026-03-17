using System;
using System.Collections.Generic;

class Program
{
    public class Student
    {
        public int id;
        public string Name;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        List<Student> dsSinhVien = new List<Student>();

        Student sv1 = new Student { id = 1, Name = "Truong Cong Minh Hai" };
        dsSinhVien.Add(sv1);

        Student sv2 = new Student { id = 2, Name = "Nguyen Thi Ngoc Truc" };
        dsSinhVien.Add(sv2);

        Console.WriteLine("Danh sach sinh vien:");
        foreach (Student sv in dsSinhVien)
            Console.WriteLine(sv.Name);

        Console.Write("Nhap ten sinh vien can tim: ");
        string tenSV = Console.ReadLine();

        bool timSV = false;

        foreach (Student sv in dsSinhVien)
            if (tenSV == sv.Name)
            {
                timSV = true;
                break;
            }

        if (timSV == true)
            Console.WriteLine("Tim thay sinh vien");
        else
            Console.WriteLine("Khong tim thay sinh vien");

        Console.ReadLine();
    }
}