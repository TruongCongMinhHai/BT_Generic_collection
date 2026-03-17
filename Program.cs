using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        List<int> ds = new List<int>();
        List<int> ketQua = new List<int>();

        Console.Write("Nhap so luong phan tu: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.Write("Nhap phan tu thu {0}: ", i + 1);
            int so = int.Parse(Console.ReadLine();
            ds.Add(so);
        }

        foreach (int i in ds)
            if (!ketQua.Contains(i))
                ketQua.Add(i);

        Console.WriteLine("Danh sach khong trung:");
        foreach (int i in ketQua)
            Console.Write("{0} ", i);

        Console.ReadLine();
    }
}