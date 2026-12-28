
using System;

class Phanso
{
    private int ts, ms;

    public Phanso()
    {
        ts = 0;
        ms = 1;
    }

    public Phanso(int tu, int mau)
    {
        ts = tu;
        ms = mau;
    }

    public void Nhap()
    {
        Console.Write("Nhap tu so: ");
        ts = int.Parse(Console.ReadLine());

        do
        {
            Console.Write("Nhap mau so: ");
            ms = int.Parse(Console.ReadLine());

            if (ms == 0)
                Console.WriteLine("Mau so phai khac 0!");

        } while (ms == 0);
    }

    public Phanso Cong(Phanso p)
    {
        Phanso kq = new Phanso();

        kq.ts = ts * p.ms + p.ts * ms;
        kq.ms = ms * p.ms;

        return kq;
    }

    public Phanso Cong(int x)
    {
        Phanso kq = new Phanso();

        kq.ts = ts + x * ms;
        kq.ms = ms;

        return kq;
    }

    public Phanso Tru(Phanso p)
    {
        Phanso kq = new Phanso();

        kq.ts = ts * p.ms - p.ts * ms;
        kq.ms = ms * p.ms;

        return kq;
    }

    public Phanso Tru(int x)
    {
        Phanso kq = new Phanso();

        kq.ts = ts - x * ms;
        kq.ms = ms;

        return kq;
    }

    public void Hien()
    {
        Console.WriteLine(ts + "/" + ms);
    }
}

class Program
{
    static void Main()
    {
        Phanso p1 = new Phanso(1, 2);
        Phanso p2 = new Phanso(2, 3);

        Phanso tong1 = p1.Cong(p2);
        Phanso tong2 = p1.Cong(2);

        Phanso hieu1 = p1.Tru(p2);
        Phanso hieu2 = p1.Tru(2);

        Console.Write("P1 + P2 = ");
        tong1.Hien();

        Console.Write("P1 + 2 = ");
        tong2.Hien();

        Console.Write("P1 - P2 = ");
        hieu1.Hien();

        Console.Write("P1 - 2 = ");
        hieu2.Hien();
    }
}
