using System; // Thư viện cơ bản để sử dụng Console

class Program
{
    static void Main()
    {
        int n; // Khai báo biến n kiểu số nguyên

        // Bắt người dùng nhập lại nếu n <= 0
        do
        {
            Console.Write("Nhap n (n > 0): ");
            n = int.Parse(Console.ReadLine());
            // Đọc dữ liệu từ bàn phím và chuyển sang kiểu int
        }
        while (n <= 0);

        double s = 0;
        // Biến lưu tổng, dùng kiểu double để lưu số thực

        for (int i = 1; i <= n; i++)
        {
            // Vòng lặp chạy từ 1 đến n

            s += 1.0 / i;

            // Tương đương:
            // s = s + (1.0 / i);

            // Dùng 1.0 để thực hiện phép chia thực
            // Nếu dùng 1 / i sẽ là phép chia nguyên
        }

        Console.WriteLine("Tong S = {0:F2}", s);

        // {0:F2}:
        // F2 = hiển thị 2 chữ số sau dấu phẩy
        // Ví dụ 2.283333 => 2.28

        Console.ReadKey();

        // Dừng màn hình console
        // Chờ người dùng nhấn phím bất kỳ
    }
}