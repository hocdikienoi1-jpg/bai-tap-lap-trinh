
using System;

class TienDien
{
    private string hoTen;
    private string diaChi;
    private int soCongToTruoc;
    private int soCongToNay;

    public TienDien()
    {
        hoTen = "";
        diaChi = "";
        soCongToTruoc = 0;
        soCongToNay = 0;
    }

    public TienDien(string hoTen, string diaChi, int truoc, int nay)
    {
        this.hoTen = hoTen;
        this.diaChi = diaChi;
        soCongToTruoc = truoc;
        soCongToNay = nay;
    }

    public virtual void Nhap()
    {
        Console.Write("Nhap ho ten chu ho: ");
        hoTen = Console.ReadLine();

        Console.Write("Nhap dia chi: ");
        diaChi = Console.ReadLine();

        Console.Write("Nhap so cong to thang truoc: ");
        soCongToTruoc = int.Parse(Console.ReadLine());

        Console.Write("Nhap so cong to thang nay: ");
        soCongToNay = int.Parse(Console.ReadLine());
    }

    public virtual void Hien()
    {
        Console.WriteLine("Ho ten: " + hoTen);
        Console.WriteLine("Dia chi: " + diaChi);
        Console.WriteLine("So cong to thang truoc: " + soCongToTruoc);
        Console.WriteLine("So cong to thang nay: " + soCongToNay);
        Console.WriteLine("So dien da dung: " + SoDienDaDung);
        Console.WriteLine("Tien dien: " + TinhTienDien() + " VND");
    }

    public int SoDienDaDung
    {
        get
        {
            return soCongToNay - soCongToTruoc;
        }
    }

    public virtual double TinhTienDien()
    {
        return SoDienDaDung * 500;
    }
}

class TienDienMoi : TienDien
{
    private int dinhMuc;

    public TienDienMoi() : base()
    {
        dinhMuc = 0;
    }

    public TienDienMoi(string hoTen, string diaChi,
                       int truoc, int nay, int dinhMuc)
        : base(hoTen, diaChi, truoc, nay)
    {
        this.dinhMuc = dinhMuc;
    }

    public override void Nhap()
    {
        base.Nhap();

        Console.Write("Nhap dinh muc dien: ");
        dinhMuc = int.Parse(Console.ReadLine());
    }

    public override double TinhTienDien()
    {
        if (SoDienDaDung <= dinhMuc)
        {
            return SoDienDaDung * 500;
        }
        else
        {
            return dinhMuc * 500 +
                   (SoDienDaDung - dinhMuc) * 600;
        }
    }

    public override void Hien()
    {
        base.Hien();
        Console.WriteLine("Dinh muc: " + dinhMuc);
    }
}

class Program
{
    static void Main(string[] args)
    {
        TienDien a = new TienDien();

        Console.WriteLine("===== NHAP TIEN DIEN CU =====");
        a.Nhap();

        Console.WriteLine("\n===== THONG TIN TIEN DIEN CU =====");
        a.Hien();

        TienDienMoi b = new TienDienMoi();

        Console.WriteLine("\n===== NHAP TIEN DIEN MOI =====");
        b.Nhap();

        Console.WriteLine("\n===== THONG TIN TIEN DIEN MOI =====");
        b.Hien();
    }
}
