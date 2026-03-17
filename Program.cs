using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        List<int> ds = new List<int>();

        Console.Write("Nhap so luong phan tu: ");
        int n = int.Parse(Console.ReadLine());

        int tong = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write("Nhap phan tu thu {0}: ", i + 1);
            int so = int.Parse(Console.ReadLine());

            ds.Add(so);
            tong += so;
        }

        Console.WriteLine("Tong cac phan tu trong danh sach: {0}", tong);

        Console.ReadLine();
    }
}