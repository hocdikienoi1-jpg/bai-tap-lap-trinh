
using System;

class MaTran
{
    private static int n;
    private double[,] a;

    public static int N
    {
        get { return n; }
        set { n = value; }
    }

    public double this[int i, int j]
    {
        get { return a[i, j]; }
        set { a[i, j] = value; }
    }

    public MaTran()
    {
        a = new double[n, n];
    }

    public MaTran(MaTran mt)
    {
        a = new double[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                a[i, j] = mt.a[i, j];
            }
        }
    }

    public void Nhap()
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write("a[{0},{1}] = ", i, j);
                a[i, j] = double.Parse(Console.ReadLine());
            }
        }
    }

    public void Hien()
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(a[i, j] + "\t");
            }

            Console.WriteLine();
        }
    }

    public MaTran Tong(MaTran mt)
    {
        MaTran kq = new MaTran();

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                kq.a[i, j] = a[i, j] + mt.a[i, j];
            }
        }

        return kq;
    }
}

class QuanLy
{
    private MaTran[] ds;

    public void Nhap()
    {
        Console.Write("Nhap cap ma tran n: ");
        MaTran.N = int.Parse(Console.ReadLine());

        Console.Write("Nhap so luong ma tran: ");
        int m = int.Parse(Console.ReadLine());

        ds = new MaTran[m];

        for (int i = 0; i < m; i++)
        {
            Console.WriteLine("\nNhap ma tran thu " + (i + 1));

            ds[i] = new MaTran();
            ds[i].Nhap();
        }
    }

    public void Hien()
    {
        for (int i = 0; i < ds.Length; i++)
        {
            Console.WriteLine("\nMa tran thu " + (i + 1));
            ds[i].Hien();
        }
    }

    public MaTran Tong()
    {
        MaTran kq = new MaTran(ds[0]);

        for (int i = 1; i < ds.Length; i++)
        {
            kq = kq.Tong(ds[i]);
        }

        return kq;
    }
}

class Program
{
    static void Main(string[] args)
    {
        QuanLy ql = new QuanLy();

        ql.Nhap();

        Console.WriteLine("\nDANH SACH CAC MA TRAN");
        ql.Hien();

        Console.WriteLine("\nTONG CAC MA TRAN");

        MaTran kq = ql.Tong();
        kq.Hien();
    }
}
