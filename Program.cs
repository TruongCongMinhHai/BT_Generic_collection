using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        List<int> ds = new List<int>();
        Dictionary<int, int> dem = new Dictionary<int, int>();

        Console.Write("Nhap so luong phan tu: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.Write("Nhap phan tu thu {0}: ", i + 1);
            int so = int.Parse(Console.ReadLine());
            ds.Add(so);
        }

        foreach (int i in ds)
            if (dem.ContainsKey(i))
                dem[i]++;
            else
                dem[i] = 1;

        int maxSo = ds[0];
        int maxLan = 0;

        foreach (var item in dem)
            if (item.Value > maxLan)
            {
                maxLan = item.Value;
                maxSo = item.Key;
            }

        Console.WriteLine("So xuat hien nhieu nhat: " + maxSo);
        Console.WriteLine("So lan: " + maxLan);

        Console.ReadLine();
    }
}