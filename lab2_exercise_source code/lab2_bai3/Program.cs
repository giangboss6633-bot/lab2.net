using System;
// Thư viện cơ bản của C#
// Chứa Console, Math, String,...

class Program
{
    static void Main()
    {
        Console.Write("Nhap n: ");
        // Hiển thị yêu cầu nhập

        int n = int.Parse(Console.ReadLine());
        // Đọc dữ liệu bàn phím
        // Chuyển từ chuỗi sang số nguyên

        bool laNguyenTo = true;
        // Giả sử ban đầu n là số nguyên tố

        if (n < 2)
        {
            laNguyenTo = false;
            // Các số nhỏ hơn 2 không phải số nguyên tố
        }
        else
        {
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                // Kiểm tra các ước từ 2 đến căn bậc hai của n

                if (n % i == 0)
                {
                    // Nếu chia hết cho i

                    laNguyenTo = false;
                    // Không phải số nguyên tố

                    break;
                    // Thoát vòng lặp ngay
                }
            }
        }

        if (laNguyenTo)
        {
            Console.WriteLine("{0} la so nguyen to", n);
        }
        else
        {
            Console.WriteLine("{0} khong phai la so nguyen to", n);
        }

        Console.ReadKey();
        // Dừng màn hình console
    }
}