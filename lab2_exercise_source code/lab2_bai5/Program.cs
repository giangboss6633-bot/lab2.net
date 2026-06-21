using System; // Thư viện dùng Console

class Program
{
    static void Main()
    {
        Console.Write("Nhap n: ");
        int n = int.Parse(Console.ReadLine());
        // Nhập số lượng số Fibonacci cần hiển thị

        int f1 = 0;
        // Số Fibonacci thứ nhất

        int f2 = 1;
        // Số Fibonacci thứ hai

        Console.Write("Day Fibonacci: ");

        for (int i = 1; i <= n; i++)
        {
            // Lặp n lần để sinh n số Fibonacci

            Console.Write(f1 + " ");
            // In số Fibonacci hiện tại

            int f3 = f1 + f2;
            // Tính số Fibonacci tiếp theo
            // f3 = tổng của 2 số trước đó

            f1 = f2;
            // Đưa số thứ hai lên vị trí thứ nhất

            f2 = f3;
            // Đưa số mới tính được lên vị trí thứ hai
        }

        Console.ReadKey();
        // Dừng màn hình để xem kết quả
    }
}