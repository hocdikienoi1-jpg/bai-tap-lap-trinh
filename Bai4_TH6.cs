
using System;
using System.Collections.Generic;

class DichVu
{
    public virtual double TinhTien()
    {
        return 0;
    }

    public virtual void Nhap()
    {
    }
}

class GiatTay : DichVu
{
    private double soKg;
    private double donGia;

    public override void Nhap()
    {
        Console.Write("Nhap so kg quan ao: ");
        soKg = double.Parse(Console.ReadLine());

        Console.Write("Nhap don gia/kg: ");
        donGia = double.Parse(Console.ReadLine());
    }

    public override double TinhTien()
    {
        double tien = soKg * donGia;

        if (soKg > 10)
            tien = tien * 0.95;

        return tien;
    }
}

class ThueXe : DichVu
{
    private double soGio;
    private double donGia;

    public override void Nhap()
    {
        Console.Write("Nhap so gio thue xe: ");
        soGio = double.Parse(Console.ReadLine());

        Console.Write("Nhap don gia/gio: ");
        donGia = double.Parse(Console.ReadLine());
    }

    public override double TinhTien()
    {
        double tien = soGio * donGia;

        if (soGio > 7)
            tien = tien * 0.9;

        return tien;
    }
}

class HoaDon
{
    private string maKH;
    private string tenKH;
    private List<DichVu> danhSachDichVu = new List<DichVu>();

    public void Nhap()
    {
        Console.Write("Nhap ma khach hang: ");
        maKH = Console.ReadLine();

        Console.Write("Nhap ten khach hang: ");
        tenKH = Console.ReadLine();

        Console.WriteLine("1. Dich vu giat tay");
        Console.WriteLine("2. Dich vu thue xe");

        Console.Write("Nhap so luong dich vu: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.Write("Chon dich vu (1-Giat tay, 2-Thue xe): ");
            int chon = int.Parse(Console.ReadLine());

            DichVu dv;

            if (chon == 1)
                dv = new GiatTay();
            else
                dv = new ThueXe();

            dv.Nhap();
            danhSachDichVu.Add(dv);
        }
    }

    public double TinhTriGia()
    {
        double tongTien = 0;

        foreach (DichVu dv in danhSachDichVu)
        {
            tongTien += dv.TinhTien();
        }

        return tongTien;
    }

    public void Xuat()
    {
        Console.WriteLine("\n===== HOA DON KHACH SAN =====");
        Console.WriteLine("Ma khach hang: " + maKH);
        Console.WriteLine("Ten khach hang: " + tenKH);
        Console.WriteLine("Tri gia hoa don: " + TinhTriGia().ToString("N0") + " VND");
    }
}

class Program
{
    static void Main(string[] args)
    {
        HoaDon hd = new HoaDon();

        hd.Nhap();
        hd.Xuat();

        Console.ReadKey();
    }
}
