using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        List<int> ds = new List<int>() { 1, 2, 3, 4, 5 };

        Console.WriteLine("Danh sach khi chua dao nguoc:");
        foreach (int i in ds)
            Console.Write(i + " ");

        ds.Reverse();

        Console.WriteLine("\nDanh sach sau khi dao nguoc:");
        foreach (int i in ds)
            Console.Write(i + " ");

        Console.ReadLine();
    }
}