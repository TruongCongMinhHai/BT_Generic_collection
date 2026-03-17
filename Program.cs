using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        List<string> ds = new List<string>();

        ds.Add("Hai");
        ds.Add("Nga");
        ds.Add("Truc");
        ds.Add("Lan");

        Console.WriteLine("Danh sach truoc khi xoa:");
        foreach (string i in ds)
            Console.WriteLine(i);

        Console.Write("Nhap ten can xoa: ");
        string tenXoa = Console.ReadLine();

        if (ds.Remove(tenXoa))
            Console.WriteLine("Da xoa ten '{0}' khoi danh sach", tenXoa);
        else
            Console.WriteLine("Khong tim thay ten trong danh sach");

        Console.WriteLine("Danh sach sau khi xoa:");
        foreach (string i in ds)
            Console.WriteLine(i);

        Console.ReadLine();
    }
}