using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        Console.Write("Nhap chuoi: ");
        string s = Console.ReadLine();

        Dictionary<char, int> dem = new Dictionary<char, int>();

        foreach (char c in s)
            if (dem.ContainsKey(c))
                dem[c]++;
            else
                dem[c] = 1;

        Console.WriteLine("So lan xuat hien:");
        foreach (var item in dem)
            Console.WriteLine(item.Key + " : " + item.Value);

        Console.ReadLine();
    }
}