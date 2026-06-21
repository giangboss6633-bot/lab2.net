using System; // Thư viện sử dụng Console

class Program
{
    static void Main()
    {
        int n;

        do
        {
            Console.Write("Nhap n (n > 0): ");
            n = int.Parse(Console.ReadLine());

            // Nhập n từ bàn phím
            // Nếu n <= 0 sẽ yêu cầu nhập lại
        }
        while (n <= 0);

        int tong = 0;
        // Biến lưu tổng

        Console.WriteLine("Cac so chia het cho 3 hoac 5 la:");

        for (int i = 1; i <= n; i++)
        {
            // Duyệt từ 1 đến n

            if (i % 3 == 0 || i % 5 == 0)
            {
                // Kiểm tra i chia hết cho 3 hoặc 5

                Console.Write(i + " ");
                // In số thỏa mãn

                tong += i;
                // Cộng vào tổng
                // tương đương: tong = tong + i;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Tong = " + tong);

        Console.ReadKey();
        // Dừng màn hình Console
    }
}