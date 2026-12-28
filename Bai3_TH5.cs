
using System;

class MaTran
{
    protected int[,] a;
    protected int n, m;

    public MaTran()
    {
        n = 0;
        m = 0;
    }

    public MaTran(int n, int m)
    {
        this.n = n;
        this.m = m;
        a = new int[n, m];
    }

    public virtual void Nhap()
    {
        Console.Write("Nhap so dong: ");
        n = int.Parse(Console.ReadLine());

        Console.Write("Nhap so cot: ");
        m = int.Parse(Console.ReadLine());

        a = new int[n, m];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write("a[" + i + "," + j + "] = ");
                a[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    public virtual void Hien()
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write(a[i, j] + "\t");
            }

            Console.WriteLine();
        }
    }
}

class MaTranVuong : MaTran
{
    public MaTranVuong() : base()
    {
    }

    public MaTranVuong(int n) : base(n, n)
    {
    }

    public override void Nhap()
    {
        Console.Write("Nhap cap ma tran vuong: ");
        n = int.Parse(Console.ReadLine());

        m = n;
        a = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write("a[" + i + "," + j + "] = ");
                a[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    public double getDeterminant()
    {
        if (n == 1)
            return a[0, 0];

        if (n == 2)
            return a[0, 0] * a[1, 1] - a[0, 1] * a[1, 0];

        double det = 0;

        for (int j = 0; j < n; j++)
        {
            int[,] b = new int[n - 1, n - 1];

            for (int x = 1; x < n; x++)
            {
                int cot = 0;

                for (int y = 0; y < n; y++)
                {
                    if (y == j)
                        continue;

                    b[x - 1, cot] = a[x, y];
                    cot++;
                }
            }

            MaTranVuong mt = new MaTranVuong(n - 1);
            mt.a = b;

            det += Math.Pow(-1, j) * a[0, j] * mt.getDeterminant();
        }

        return det;
    }

    public int duongCheoChinh()
    {
        int tong = 0;

        for (int i = 0; i < n; i++)
        {
            tong += a[i, i];
        }

        return tong;
    }

    public int duongCheoPhu()
    {
        int tong = 0;

        for (int i = 0; i < n; i++)
        {
            tong += a[i, n - 1 - i];
        }

        return tong;
    }

    public int duongCheoChinhK(int k)
    {
        int tong = 0;

        for (int i = 0; i < n; i++)
        {
            int j = i + k;

            if (j >= 0 && j < n)
                tong += a[i, j];
        }

        return tong;
    }

    public int duongCheoPhuK(int k)
    {
        int tong = 0;

        for (int i = 0; i < n; i++)
        {
            int j = n - 1 - i + k;

            if (j >= 0 && j < n)
                tong += a[i, j];
        }

        return tong;
    }
}

class Program
{
    static void Main(string[] args)
    {
        MaTranVuong mt = new MaTranVuong();

        mt.Nhap();

        Console.WriteLine("\nMa tran vua nhap:");
        mt.Hien();

        Console.WriteLine("\nDinh thuc: " + mt.getDeterminant());

        Console.WriteLine("Tong duong cheo chinh: " +
                          mt.duongCheoChinh());

        Console.WriteLine("Tong duong cheo phu: " +
                          mt.duongCheoPhu());

        Console.Write("Nhap k: ");
        int k = int.Parse(Console.ReadLine());

        Console.WriteLine("Tong duong cheo chinh thu k: " +
                          mt.duongCheoChinhK(k));

        Console.WriteLine("Tong duong cheo phu thu k: " +
                          mt.duongCheoPhuK(k));
    }
}
