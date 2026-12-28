
using System;

class NhanVien
{
    protected string hoten;
    protected string ngaysinh;
    protected string diachi;

    public virtual void Nhap()
    {
        Console.Write("Ho ten: ");
        hoten = Console.ReadLine();

        Console.Write("Ngay sinh: ");
        ngaysinh = Console.ReadLine();

        Console.Write("Dia chi: ");
        diachi = Console.ReadLine();
    }

    public virtual void Xuat()
    {
        Console.WriteLine("Ho ten: " + hoten);
        Console.WriteLine("Ngay sinh: " + ngaysinh);
        Console.WriteLine("Dia chi: " + diachi);
    }

    public virtual decimal TinhLuong()
    {
        return 0;
    }
}

class NVSX : NhanVien
{
    private int sosanpham;

    public override void Nhap()
    {
        base.Nhap();

        Console.Write("So san pham: ");
        sosanpham = int.Parse(Console.ReadLine());
    }

    public override void Xuat()
    {
        base.Xuat();

        Console.WriteLine("So san pham: " + sosanpham);
        Console.WriteLine("Luong: " + TinhLuong().ToString("N0") + " dong");
    }

    public override decimal TinhLuong()
    {
        return sosanpham * 20000;
    }
}

class NVCN : NhanVien
{
    private int songaycong;

    public override void Nhap()
    {
        base.Nhap();

        Console.Write("So ngay cong: ");
        songaycong = int.Parse(Console.ReadLine());
    }

    public override void Xuat()
    {
        base.Xuat();

        Console.WriteLine("So ngay cong: " + songaycong);
        Console.WriteLine("Luong: " + TinhLuong().ToString("N0") + " dong");
    }

    public override decimal TinhLuong()
    {
        return songaycong * 50000;
    }
}

class NVQL : NhanVien
{
    private decimal hesoluong;
    private decimal luongcoban;

    public override void Nhap()
    {
        base.Nhap();

        Console.Write("He so luong: ");
        hesoluong = decimal.Parse(Console.ReadLine());

        Console.Write("Luong co ban: ");
        luongcoban = decimal.Parse(Console.ReadLine());
    }

    public override void Xuat()
    {
        base.Xuat();

        Console.WriteLine("He so luong: " + hesoluong);
        Console.WriteLine("Luong co ban: " + luongcoban.ToString("N0"));
        Console.WriteLine("Luong: " + TinhLuong().ToString("N0") + " dong");
    }

    public override decimal TinhLuong()
    {
        return hesoluong * luongcoban;
    }
}

class DSNV
{
    private int soluongnv;
    private NhanVien[] ds;

    public void NhapDS()
    {
        Console.Write("Nhap so luong nhan vien: ");
        soluongnv = int.Parse(Console.ReadLine());

        ds = new NhanVien[soluongnv];

        for (int i = 0; i < soluongnv; i++)
        {
            Console.WriteLine("\nNhan vien thu " + (i + 1));
            Console.WriteLine("1. Nhan vien san xuat");
            Console.WriteLine("2. Nhan vien cong nhat");
            Console.WriteLine("3. Nhan vien quan ly");

            Console.Write("Chon loai nhan vien: ");
            int chon = int.Parse(Console.ReadLine());

            if (chon == 1)
            {
                ds[i] = new NVSX();
            }
            else if (chon == 2)
            {
                ds[i] = new NVCN();
            }
            else if (chon == 3)
            {
                ds[i] = new NVQL();
            }
            else
            {
                Console.WriteLine("Lua chon khong hop le!");
                i--;
                continue;
            }

            ds[i].Nhap();
        }
    }

    public void XuatDS()
    {
        for (int i = 0; i < soluongnv; i++)
        {
            Console.WriteLine("\n===== NHAN VIEN " + (i + 1) + " =====");
            ds[i].Xuat();
        }
    }

    public void XuatLuong()
    {
        Console.WriteLine("\n===== BANG LUONG NHAN VIEN =====");

        for (int i = 0; i < soluongnv; i++)
        {
            Console.WriteLine(
                "Nhan vien: " + ds[i].GetType().Name +
                " | Luong: " + ds[i].TinhLuong().ToString("N0") + " dong"
            );
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        DSNV ds = new DSNV();

        ds.NhapDS();

        Console.WriteLine("\n===== DANH SACH NHAN VIEN =====");
        ds.XuatDS();

        ds.XuatLuong();

        Console.ReadKey();
    }
}
