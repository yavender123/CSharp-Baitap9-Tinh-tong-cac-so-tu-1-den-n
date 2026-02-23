using System;
class Bai9
{
    static void Main(string[] args)
    {
        //Opening
        Console.WriteLine($"Hello!");

        //Nhap so nguyen
        Console.WriteLine($"Nhap so n: ");
        int n = int.Parse(Console.ReadLine()!);

        //Dieu kien
        int tong = 0;
        
        for (int i = 1; i <= n; i++)
        {
            tong += i;
        }

        //In ra destop
        Console.WriteLine($"Tong tu 1 den {n} la: {tong}");
    }
}