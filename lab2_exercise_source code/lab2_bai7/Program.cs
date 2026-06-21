using System; // Thư viện sử dụng Console

class Program
{
    static void Main()
    {
        Console.Write("Nhap n: ");
        int n = int.Parse(Console.ReadLine());
        // Nhập số nguyên từ bàn phím

        int dem = 0;
        // Biến đếm số chữ số

        if (n == 0)
        {
            dem = 1;
            // Số 0 có 1 chữ số
        }
        else
        {
            while (n > 0)
            {
                dem++;
                // Tăng số lượng chữ số lên 1

                n = n / 10;
                // Loại bỏ chữ số cuối cùng
            }
        }

        Console.WriteLine("So chu so = " + dem);

        Console.ReadKey();
        // Dừng màn hình Console
    }
}