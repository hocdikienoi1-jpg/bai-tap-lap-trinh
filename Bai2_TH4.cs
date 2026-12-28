
using System;

class NhanVien
{
    private string hoTen;
    private string queQuan;
    private double heSoLuong;
    private static double luongCoBan;

    public string HoTen
    {
        get { return hoTen; }
        set { hoTen = value; }
    }

    public string QueQuan
    {
        get { return queQuan; }
        set { queQuan = value; }
    }

    public double HeSoLuong
    {
        get { return heSoLuong; }
        set { heSoLuong = value; }
    }

    public static double LuongCoBan
    {
        get { return luongCoBan; }
        set { luongCoBan = value; }
    }

    public void Nhap()
    {
        Console.Write("Ho ten: ");
        hoTen = Console.ReadLine();

        Console.Write("Que quan: ");
        queQuan = Console.ReadLine();

        Console.Write("He so luong: ");
        heSoLuong = double.Parse(Console.ReadLine());
    }

    public double TinhLuong()
    {
        return heSoLuong * luongCoBan;
    }

    public void Hien()
    {
        Console.WriteLine("{0,-20} {1,-15} {2,-10} {3,-15}",
            hoTen, queQuan, heSoLuong, TinhLuong());
    }
}

class QuanLy
{
    private NhanVien[] ds;

    public void Nhap()
    {
        Console.Write("Nhap luong co ban: ");
        NhanVien.LuongCoBan = double.Parse(Console.ReadLine());

        Console.Write("Nhap so luong nhan vien: ");
        int n = int.Parse(Console.ReadLine());

        ds = new NhanVien[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("\nNhan vien thu " + (i + 1));

            ds[i] = new NhanVien();
            ds[i].Nhap();
        }
    }

    public void Hien()
    {
        Console.WriteLine(
            "\n{0,-20} {1,-15} {2,-10} {3,-15}",
            "Ho ten", "Que quan", "He so", "Luong");

        foreach (NhanVien nv in ds)
        {
            nv.Hien();
        }
    }

    public void TimHeSoLuongCaoNhat()
    {
        double max = ds[0].HeSoLuong;

        foreach (NhanVien nv in ds)
        {
            if (nv.HeSoLuong > max)
            {
                max = nv.HeSoLuong;
            }
        }

        Console.WriteLine("\nNHAN VIEN CO HE SO LUONG CAO NHAT");

        foreach (NhanVien nv in ds)
        {
            if (nv.HeSoLuong == max)
            {
                nv.Hien();
            }
        }
    }

    public void SapXep()
    {
        for (int i = 0; i < ds.Length - 1; i++)
        {
            for (int j = i + 1; j < ds.Length; j++)
            {
                if (string.Compare(ds[i].HoTen, ds[j].HoTen,
                    StringComparison.CurrentCultureIgnoreCase) > 0)
                {
                    NhanVien temp = ds[i];
                    ds[i] = ds[j];
                    ds[j] = temp;
                }
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        QuanLy ql = new QuanLy();

        ql.Nhap();

        Console.WriteLine("\nDANH SACH NHAN VIEN");
        ql.Hien();

        ql.TimHeSoLuongCaoNhat();

        ql.SapXep();

        Console.WriteLine("\nDANH SACH SAU KHI SAP XEP");
        ql.Hien();
    }
}
