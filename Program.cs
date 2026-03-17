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
            Console.WriteLine("Id: {0} - Ten: {1}", sv.id, sv.Name);

        Console.Write("Nhap id can xoa: ");
        int idXoa = int.Parse(Console.ReadLine());

        Student svXoa = null;

        foreach (Student sv in dsSinhVien)
            if (idXoa == sv.id)
            {
                svXoa = sv;
                break;
            }

        if (svXoa != null)
        {
            dsSinhVien.Remove(svXoa);
            Console.WriteLine("Da xoa id {0} khoi danh sach", idXoa);
        }
        else
            Console.WriteLine("Khong tim thay id {0} trong danh sach", idXoa);

        Console.WriteLine("Danh sach sau khi xoa:");
        foreach (Student sv in dsSinhVien)
            Console.WriteLine("Id: {0} - Ten: {1}", sv.id, sv.Name);

        Console.ReadLine();
    }
}