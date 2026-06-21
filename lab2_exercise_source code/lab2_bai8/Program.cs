using System; // Thư viện sử dụng Console

class Program
{
    static void Main()
    {
        Console.Write("Nhap n: ");
        int n = int.Parse(Console.ReadLine());
        // Nhập số nguyên dương

        int tong = 0;
        // Biến lưu tổng các chữ số

        int soGoc = n;
        // Lưu lại giá trị ban đầu để hiển thị kết quả

        while (n > 0)
        {
            int chuSo = n % 10;
            // Lấy chữ số cuối cùng

            tong += chuSo;
            // Cộng chữ số vào tổng

            n = n / 10;
            // Loại bỏ chữ số cuối cùng
        }

        Console.WriteLine("Tong cac chu so cua {0} la: {1}", soGoc, tong);

        Console.ReadKey();
        // Dừng màn hình Console
    }
}