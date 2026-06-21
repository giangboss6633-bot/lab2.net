using System;

class Program
{
    static void Main()
    {
        int n;

        // Nhập lại nếu n <= 0
        do
        {
            Console.Write("Nhap n (n > 0): ");
            n = int.Parse(Console.ReadLine());
        }
        while (n <= 0);

        int s = 0;
        int i = 2;

        // Tính tổng bằng while
        while (i <= n)
        {
            s += i;
            i += 2;
        }

        Console.WriteLine("Tong cac so chan tu 2 den {0} la: {1}", n, s);

        Console.ReadKey();
    }
}