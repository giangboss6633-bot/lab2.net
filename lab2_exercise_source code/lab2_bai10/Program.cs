using System; // Thư viện sử dụng Console

class Program
{
    static void Main()
    {
        int chon;

        do
        {
            Console.Clear();
            // Xóa màn hình trước khi hiển thị menu mới

            Console.WriteLine("===== MENU CHUONG TRINH =====");
            Console.WriteLine("1. Tinh tong so chan");
            Console.WriteLine("2. Tinh tong nghich dao");
            Console.WriteLine("3. Kiem tra so nguyen to");
            Console.WriteLine("4. Kiem tra tam giac");
            Console.WriteLine("5. Hien thi day Fibonacci");
            Console.WriteLine("0. Thoat");
            Console.Write("Nhap lua chon: ");

            chon = int.Parse(Console.ReadLine());

            switch (chon)
            {
                case 1:
                    {
                        Console.Write("Nhap n: ");
                        int n = int.Parse(Console.ReadLine());

                        int tong = 0;

                        for (int i = 2; i <= n; i += 2)
                        {
                            tong += i;
                        }

                        Console.WriteLine("Tong so chan = " + tong);
                        break;
                    }

                case 2:
                    {
                        Console.Write("Nhap n: ");
                        int n = int.Parse(Console.ReadLine());

                        double tong = 0;

                        for (int i = 1; i <= n; i++)
                        {
                            tong += 1.0 / i;
                        }

                        Console.WriteLine("Tong nghich dao = {0:F2}", tong);
                        break;
                    }

                case 3:
                    {
                        Console.Write("Nhap n: ");
                        int n = int.Parse(Console.ReadLine());

                        bool laNguyenTo = true;

                        if (n < 2)
                            laNguyenTo = false;
                        else
                        {
                            for (int i = 2; i <= Math.Sqrt(n); i++)
                            {
                                if (n % i == 0)
                                {
                                    laNguyenTo = false;
                                    break;
                                }
                            }
                        }

                        if (laNguyenTo)
                            Console.WriteLine("La so nguyen to");
                        else
                            Console.WriteLine("Khong phai so nguyen to");

                        break;
                    }

                case 4:
                    {
                        Console.Write("Nhap a: ");
                        double a = double.Parse(Console.ReadLine());

                        Console.Write("Nhap b: ");
                        double b = double.Parse(Console.ReadLine());

                        Console.Write("Nhap c: ");
                        double c = double.Parse(Console.ReadLine());

                        if (a + b > c &&
                            a + c > b &&
                            b + c > a)
                        {
                            Console.WriteLine("La tam giac");
                        }
                        else
                        {
                            Console.WriteLine("Khong phai tam giac");
                        }

                        break;
                    }

                case 5:
                    {
                        Console.Write("Nhap n: ");
                        int n = int.Parse(Console.ReadLine());

                        int f1 = 0;
                        int f2 = 1;

                        Console.Write("Day Fibonacci: ");

                        for (int i = 1; i <= n; i++)
                        {
                            Console.Write(f1 + " ");

                            int f3 = f1 + f2;

                            f1 = f2;
                            f2 = f3;
                        }

                        Console.WriteLine();
                        break;
                    }

                case 0:
                    {
                        Console.WriteLine("Dang thoat chuong trinh...");
                        break;
                    }

                default:
                    {
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                    }
            }

            if (chon != 0)
            {
                Console.WriteLine("\nNhan phim bat ky de quay lai menu...");
                Console.ReadKey();
            }

        } while (chon != 0);
    }
}