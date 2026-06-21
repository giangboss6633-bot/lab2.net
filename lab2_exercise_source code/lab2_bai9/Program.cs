using System; // Thư viện sử dụng Console

class Program
{
    static void Main()
    {
        Console.Write("Nhap n: ");
        int n = int.Parse(Console.ReadLine());
        // Nhập số nguyên dương

        int tongUoc = 0;
        // Biến lưu tổng các ước của n (không tính n)

        Console.Write("Cac uoc cua " + n + " la: ");

        for (int i = 1; i < n; i++)
        {
            // Duyệt từ 1 đến n-1

            if (n % i == 0)
            {
                // Nếu i là ước của n

                Console.Write(i + " ");
                // In ước

                tongUoc += i;
                // Cộng vào tổng các ước
            }
        }

        Console.WriteLine();
        Console.WriteLine("Tong cac uoc = " + tongUoc);

        if (tongUoc == n)
        {
            Console.WriteLine(n + " la so hoan hao.");
        }
        else
        {
            Console.WriteLine(n + " khong phai la so hoan hao.");
        }

        Console.ReadKey();
        // Dừng màn hình Console
    }
}