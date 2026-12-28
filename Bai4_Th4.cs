
using System;

class PhanTu
{
    private double heso;
    private int mu;

    public PhanTu()
    {
        heso = 0;
        mu = 0;
    }

    public PhanTu(double heso, int mu)
    {
        this.heso = heso;
        this.mu = mu;
    }

    public void Nhap()
    {
        Console.Write("Nhap he so: ");
        heso = double.Parse(Console.ReadLine());
    }

    public void HienThi()
    {
        Console.Write("{0}x^{1}", heso, mu);
    }

    public double Tinh(double x)
    {
        return heso * Math.Pow(x, mu);
    }
}

class DaThuc
{
    private int n;
    private PhanTu[] p;

    public void Nhap()
    {
        Console.Write("Nhap bac da thuc: ");
        n = int.Parse(Console.ReadLine());

        p = new PhanTu[n + 1];

        for (int i = 0; i <= n; i++)
        {
            Console.WriteLine("Nhap he so a{0}:", i);

            p[i] = new PhanTu();
            p[i].Nhap();

            double heso = p[i].LayHeSo();
            p[i] = new PhanTu(heso, n - i);
        }
    }

    public void HienThi()
    {
        Console.Write("P(x) = ");

        for (int i = 0; i <= n; i++)
        {
            p[i].HienThi();

            if (i < n)
                Console.Write(" + ");
        }

        Console.WriteLine();
    }

    public double Tinh(double x)
    {
        double tong = 0;

        for (int i = 0; i <= n; i++)
        {
            tong += p[i].Tinh(x);
        }

        return tong;
    }
}

class QLDT
{
    private int n;
    private DaThuc[] ds;

    public void Nhap()
    {
        Console.Write("Nhap so luong da thuc: ");
        n = int.Parse(Console.ReadLine());

        ds = new DaThuc[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("\nNhap da thuc thu {0}:", i + 1);

            ds[i] = new DaThuc();
            ds[i].Nhap();
        }
    }

    public void HienThi()
    {
        Console.WriteLine("\nDANH SACH DA THUC:");

        for (int i = 0; i < n; i++)
        {
            ds[i].HienThi();
        }
    }

    public double TinhTong(double x)
    {
        double tong = 0;

        for (int i = 0; i < n; i++)
        {
            tong += ds[i].Tinh(x);
        }

        return tong;
    }
}

class Program
{
    static void Main()
    {
        QLDT ql = new QLDT();

        ql.Nhap();

        ql.HienThi();

        Console.Write("\nNhap gia tri x: ");
        double x = double.Parse(Console.ReadLine());

        Console.WriteLine("Tong gia tri cac da thuc = {0}",
            ql.TinhTong(x));

        Console.ReadKey();
    }
}
