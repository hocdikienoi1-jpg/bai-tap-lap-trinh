
using System;

class TamGiac
{
    private double a, b, c;

    public TamGiac()
    {
        a = 3;
        b = 4;
        c = 5;
    }

    public TamGiac(double a, double b, double c)
    {
        this.a = a;
        this.b = b;
        this.c = c;
    }

    public virtual void Nhap()
    {
        Console.Write("Nhap canh a: ");
        a = double.Parse(Console.ReadLine());

        Console.Write("Nhap canh b: ");
        b = double.Parse(Console.ReadLine());

        Console.Write("Nhap canh c: ");
        c = double.Parse(Console.ReadLine());
    }

    public virtual void Hien()
    {
        Console.WriteLine("Canh a: " + a);
        Console.WriteLine("Canh b: " + b);
        Console.WriteLine("Canh c: " + c);
    }

    public double TinhDienTich()
    {
        if (a + b <= c || a + c <= b || b + c <= a)
            return 0;

        double p = (a + b + c) / 2;

        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }
}

class TuDien : TamGiac
{
    private double chieuCao;

    public TuDien() : base()
    {
        chieuCao = 5;
    }

    public TuDien(double a, double b, double c, double h)
        : base(a, b, c)
    {
        chieuCao = h;
    }

    public override void Nhap()
    {
        base.Nhap();

        Console.Write("Nhap chieu cao: ");
        chieuCao = double.Parse(Console.ReadLine());
    }

    public override void Hien()
    {
        base.Hien();

        Console.WriteLine("Chieu cao: " + chieuCao);
        Console.WriteLine("Dien tich day: " + TinhDienTich());
        Console.WriteLine("The tich: " + TinhTheTich());
    }

    public double TinhTheTich()
    {
        return TinhDienTich() * chieuCao / 3;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== TAM GIAC =====");

        TamGiac tg = new TamGiac();
        tg.Nhap();
        tg.Hien();

        Console.WriteLine("Dien tich: " + tg.TinhDienTich());

        Console.WriteLine("\n===== TU DIEN =====");

        TuDien td = new TuDien();
        td.Nhap();
        td.Hien();
    }
}
