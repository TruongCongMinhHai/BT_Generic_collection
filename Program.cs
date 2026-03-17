using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        List<string> ds = new List<string>()
        {
            "Hai", "Nga", "Truc", "Lan"
        };

        Console.WriteLine("Danh sach chuoi:");
        foreach (string i in ds)
            Console.WriteLine(i);

        Console.Write("Nhap chuoi kiem tra: ");
        string tenTim = Console.ReadLine();

        if (ds.Contains(tenTim))
            Console.WriteLine("Chuoi '{0}' ton tai trong danh sach", tenTim);
        else
            Console.WriteLine("Chuoi '{0}' khong ton tai trong danh sach", tenTim);

        Console.ReadLine();
    }
}