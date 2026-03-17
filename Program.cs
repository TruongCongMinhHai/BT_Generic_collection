using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Truong Cong Minh Hai - 2415053122315");
        Console.WriteLine("----------------------");

        Dictionary<string, string> dict = new Dictionary<string, string>();

        dict.Add("hello", "xin chao");
        dict.Add("book", "sach");
        dict.Add("cat", "con meo");

        Console.Write("Nhap tu tieng Anh: ");
        string tu = Console.ReadLine();

        if (dict.ContainsKey(tu))
            Console.WriteLine("Nghia: " + dict[tu]);
        else
            Console.WriteLine("Khong tim thay tu nay");

        Console.ReadLine();
    }
}