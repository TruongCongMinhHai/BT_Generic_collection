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

        for (int i = 0; i < n; i++)
        {
            Console.Write("Nhap phan tu thu {0}: ", i + 1);
            int so = int.Parse(Console.ReadLine());
            ds.Add(so);
        }

        // Sap xep tang dan
        for (int i = 0; i < ds.Count - 1; i++)
        {
            for (int j = i + 1; j < ds.Count; j++)
            {
                if (ds[i] > ds[j])
                {
                    int temp = ds[i];
                    ds[i] = ds[j];
                    ds[j] = temp;
                }
            }
        }

        Console.WriteLine("Danh sach sau khi sap xep:");
        foreach (int i in ds)
            Console.Write(i + " ");

        Console.ReadLine();
    }
}