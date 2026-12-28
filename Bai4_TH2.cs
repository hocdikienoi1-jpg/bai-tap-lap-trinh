
using System;

class DaThuc
{
    private int n;
    private double[] a;

    public DaThuc()
    {
        n = 0;
        a = null;
    }

    public DaThuc(int bac)
    {
        n = bac;
        a = new double[n + 1];
    }

    public void Nhap()
    {
        Console.Write("Nhap bac cua da thuc: ");
        n = int.Parse(Console.ReadLine());

        a = new double[n + 1];

        for (int i = 0; i <= n; i++)
        {
            Console.Write("Nhap he so a[" + i + "]: ");
            a[i] = double.Parse(Console.ReadLine());
        }
    }

    public void Hien()
    {
        for (int i = n; i >= 0; i--)
        {
            Console.Write(a[i]);

            if (i > 0)
                Console.Write("x^" + i + " + ");
        }

        Console.WriteLine();
    }

    public DaThuc Cong(DaThuc p)
    {
        int max = Math.Max(n, p.n);

        DaThuc kq = new DaThuc(max);

        for (int i = 0; i <= max; i++)
        {
            double x = (i <= n) ? a[i] : 0;
            double y = (i <= p.n) ? p.a[i] : 0;

            kq.a[i] = x + y;
        }

        return kq;
    }

    public DaThuc Tru(DaThuc p)
    {
        int max = Math.Max(n, p.n);

        DaThuc kq = new DaThuc(max);

        for (int i = 0; i <= max; i++)
        {
            double x = (i <= n) ? a[i] : 0;
            double y = (i <= p.n) ? p.a[i] : 0;

            kq.a[i] = x - y;
        }

        return kq;
    }
}

class Program
{
    static void Main()
    {
        DaThuc p = new DaThuc();
        DaThuc q = new DaThuc();

        Console.WriteLine("Nhap da thuc P:");
        p.Nhap();

        Console.WriteLine("Nhap da thuc Q:");
        q.Nhap();

        Console.Write("P(x) = ");
        p.Hien();

        Console.Write("Q(x) = ");
        q.Hien();

        DaThuc tong = p.Cong(q);
        DaThuc hieu = p.Tru(q);

        Console.Write("Tong P + Q = ");
        tong.Hien();

        Console.Write("Hieu P - Q = ");
        hieu.Hien();
    }
}
