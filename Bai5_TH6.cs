
using System;

class Phong
{
    protected int soNgay;

    public virtual void Nhap()
    {
        Console.Write("Nhap so ngay thue: ");
        soNgay = int.Parse(Console.ReadLine());
    }

    public virtual double TinhTien()
    {
        return 0;
    }
}

class PhongA : Phong
{
    private double tienDichVu;

    public override void Nhap()
    {
        base.Nhap();

        Console.Write("Nhap tien dich vu: ");
        tienDichVu = double.Parse(Console.ReadLine());
    }

    public override double TinhTien()
    {
        double tien = 80 * soNgay + tienDichVu;

        if (soNgay >= 5)
            tien *= 0.9;

        return tien;
    }
}

class PhongB : Phong
{
    public override double TinhTien()
    {
        double tien = 60 * soNgay;

        if (soNgay >= 5)
            tien *= 0.9;

        return tien;
    }
}

class PhongC : Phong
{
    public override double TinhTien()
    {
        return 40 * soNgay;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Phong phong;

        Console.WriteLine("===== KHACH SAN 5 SAO =====");
        Console.WriteLine("1. Phong loai A");
        Console.WriteLine("2. Phong loai B");
        Console.WriteLine("3. Phong loai C");

        Console.Write("Chon loai phong: ");
        int chon = int.Parse(Console.ReadLine());

        if (chon == 1)
            phong = new PhongA();
        else if (chon == 2)
            phong = new PhongB();
        else
            phong = new PhongC();

        phong.Nhap();

        Console.WriteLine("Tien phong phai tra: "
            + phong.TinhTien() + " USD");

        Console.ReadKey();
    }
}
