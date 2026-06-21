using System;

class Program
{
    static void Main()
    {
        Console.Write("Nhap canh a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Nhap canh b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Nhap canh c: ");
        double c = double.Parse(Console.ReadLine());

        // Kiểm tra điều kiện tam giác
        if (a > 0 && b > 0 && c > 0 &&
            a + b > c &&
            a + c > b &&
            b + c > a)
        {
            Console.WriteLine("Day la mot tam giac.");

            // Phân loại tam giác
            if (a == b && b == c)
            {
                Console.WriteLine("Tam giac deu.");
            }
            else if (a == b || a == c || b == c)
            {
                Console.WriteLine("Tam giac can.");
            }
            else if (a * a + b * b == c * c ||
                     a * a + c * c == b * b ||
                     b * b + c * c == a * a)
            {
                Console.WriteLine("Tam giac vuong.");
            }
            else
            {
                Console.WriteLine("Tam giac thuong.");
            }

            // Tính chu vi
            double chuVi = a + b + c;
            Console.WriteLine("Chu vi = " + chuVi);

            // Tính diện tích theo Heron
            double p = chuVi / 2;

            double dienTich =
                Math.Sqrt(p * (p - a) * (p - b) * (p - c));

            Console.WriteLine("Dien tich = {0:F2}", dienTich);
        }
        else
        {
            Console.WriteLine("Ba so vua nhap khong phai la ba canh cua tam giac.");
        }

        Console.ReadKey();
    }
}