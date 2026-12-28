
using System;

class Vecto
{
    private int n;
    private double[] a;

    public Vecto()
    {
        n = 0;
        a = new double[0];
    }

    public Vecto(int n)
    {
        this.n = n;
        a = new double[n];
    }

    public Vecto(Vecto v)
    {
        n = v.n;
        a = new double[n];

        for (int i = 0; i < n; i++)
        {
            a[i] = v.a[i];
        }
    }

    public void Nhap()
    {
        Console.Write("Nhap so phan tu: ");
        n = int.Parse(Console.ReadLine());

        a = new double[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write("a[" + i + "] = ");
            a[i] = double.Parse(Console.ReadLine());
        }
    }

    public void Hien()
    {
        Console.Write("(");

        for (int i = 0; i < n; i++)
        {
            Console.Write(a[i]);

            if (i < n - 1)
                Console.Write(", ");
        }

        Console.WriteLine(")");
    }

    public Vecto Tong(Vecto v)
    {
        if (n != v.n)
            throw new ArgumentException("Hai vector khong cung kich thuoc");

        Vecto kq = new Vecto(n);

        for (int i = 0; i < n; i++)
        {
            kq.a[i] = a[i] + v.a[i];
        }

        return kq;
    }

    public Vecto Hieu(Vecto v)
    {
        if (n != v.n)
            throw new ArgumentException("Hai vector khong cung kich thuoc");

        Vecto kq = new Vecto(n);

        for (int i = 0; i < n; i++)
        {
            kq.a[i] = a[i] - v.a[i];
        }

        return kq;
    }

    public double Tich(Vecto v)
    {
        if (n != v.n)
            throw new ArgumentException("Hai vector khong cung kich thuoc");

        double kq = 0;

        for (int i = 0; i < n; i++)
        {
            kq += a[i] * v.a[i];
        }

        return kq;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Vecto v1 = new Vecto();
        Vecto v2 = new Vecto();

        Console.WriteLine("Nhap vector thu nhat:");
        v1.Nhap();

        Console.WriteLine("\nNhap vector thu hai:");
        v2.Nhap();

        Console.Write("\nVector thu nhat: ");
        v1.Hien();

        Console.Write("Vector thu hai: ");
        v2.Hien();

        Vecto tong = v1.Tong(v2);
        Vecto hieu = v1.Hieu(v2);

        Console.Write("\nTong hai vector: ");
        tong.Hien();

        Console.Write("Hieu hai vector: ");
        hieu.Hien();

        Console.WriteLine("Tich hai vector: " + v1.Tich(v2));

        Vecto v3 = new Vecto(v1);

        Console.Write("Vector sao chep: ");
        v3.Hien();
    }
}
