
using System;

class PTBH
{
    protected double a, b, c;

    public PTBH()
    {
        a = 1;
        b = 0;
        c = 0;
    }

    public PTBH(double a, double b, double c)
    {
        this.a = a;
        this.b = b;
        this.c = c;
    }

    public virtual void Nhap()
    {
        Console.Write("Nhap a: ");
        a = double.Parse(Console.ReadLine());

        Console.Write("Nhap b: ");
        b = double.Parse(Console.ReadLine());

        Console.Write("Nhap c: ");
        c = double.Parse(Console.ReadLine());
    }

    public virtual void Giai()
    {
        if (a == 0)
        {
            Console.WriteLine("Khong phai phuong trinh bac hai!");
            return;
        }

        double delta = b * b - 4 * a * c;

        if (delta < 0)
        {
            Console.WriteLine("Phuong trinh vo nghiem");
        }
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            Console.WriteLine("Phuong trinh co nghiem kep x = " + x);
        }
        else
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

            Console.WriteLine("x1 = " + x1);
            Console.WriteLine("x2 = " + x2);
        }
    }
}

class PTTP : PTBH
{
    public PTTP() : base()
    {
    }

    public PTTP(double a, double b, double c)
        : base(a, b, c)
    {
    }

    public override void Giai()
    {
        if (a == 0)
        {
            Console.WriteLine("He so a phai khac 0!");
            return;
        }

        double delta = b * b - 4 * a * c;

        if (delta < 0)
        {
            Console.WriteLine("Phuong trinh vo nghiem");
        }
        else if (delta == 0)
        {
            double t = -b / (2 * a);

            if (t < 0)
            {
                Console.WriteLine("Phuong trinh vo nghiem");
            }
            else if (t == 0)
            {
                Console.WriteLine("Phuong trinh co nghiem x = 0");
            }
            else
            {
                double x = Math.Sqrt(t);
                Console.WriteLine("x1 = " + x);
                Console.WriteLine("x2 = " + (-x));
            }
        }
        else
        {
            double t1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double t2 = (-b - Math.Sqrt(delta)) / (2 * a);

            if (t1 >= 0)
            {
                double x = Math.Sqrt(t1);
                Console.WriteLine("x1 = " + x);
                Console.WriteLine("x2 = " + (-x));
            }

            if (t2 >= 0)
            {
                double x = Math.Sqrt(t2);
                Console.WriteLine("x3 = " + x);
                Console.WriteLine("x4 = " + (-x));
            }

            if (t1 < 0 && t2 < 0)
            {
                Console.WriteLine("Phuong trinh vo nghiem");
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== PHUONG TRINH BAC HAI =====");

        PTBH pt1 = new PTBH();
        pt1.Nhap();
        pt1.Giai();

        Console.WriteLine("\n===== PHUONG TRINH TRUNG PHUONG =====");

        PTTP pt2 = new PTTP();
        pt2.Nhap();
        pt2.Giai();
    }
}
