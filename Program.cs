using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        List<int> ds = new List<int>();
        ds.Add(1);
        ds.Add(2);
        ds.Add(3);
        ds.Add(4);
        ds.Add(5);

        Console.WriteLine("Cac phan tu trong danh sach:");
        foreach (int i in ds)
            Console.WriteLine(i);

        Console.ReadLine();
    }
}