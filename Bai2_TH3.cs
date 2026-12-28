
using System;

class Units
{
    public static double CanBacBa(double x)
    {
        if (x < 0)
            return -Math.Pow(-x, 1.0 / 3);

        return Math.Pow(x, 1.0 / 3);
    }

    public static double GiaiThua(int n)
    {
        if (n < 0)
            throw new ArgumentException("n phai >= 0");

        double gt = 1;

        for (int i = 1; i <= n; i++)
        {
            gt *= i;
        }

        return gt;
    }

    public static double ToHop(int n, int k)
    {
        if (n < 0 || k < 0 || k > n)
            throw new ArgumentException("Du lieu khong hop le");

        return GiaiThua(n) / (GiaiThua(k) * GiaiThua(n - k));
    }

    public static double ChinhHop(int n, int k)
    {
        if (n < 0 || k < 0 || k > n)
            throw new ArgumentException("Du lieu khong hop le");

        return GiaiThua(n) / GiaiThua(n - k);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Can bac 3 cua 27: " + Units.CanBacBa(27));

        Console.WriteLine("To hop C(5,2): " + Units.ToHop(5, 2));

        Console.WriteLine("Chinh hop A(5,2): " + Units.ChinhHop(5, 2));
    }
}
