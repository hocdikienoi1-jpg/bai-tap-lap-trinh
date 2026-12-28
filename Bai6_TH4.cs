
using System;

class NGUOI
{
    private string hoTen;
    private int namSinh;
    private double chieuCao;
    private double trongLuong;

    public NGUOI()
    {
        hoTen = "";
        namSinh = 2000;
        chieuCao = 1.5;
        trongLuong = 50;
    }

    public NGUOI(NGUOI n)
    {
        hoTen = n.hoTen;
        namSinh = n.namSinh;
        chieuCao = n.chieuCao;
        trongLuong = n.trongLuong;
    }

    public NGUOI(string hoTen, int namSinh, double chieuCao, double trongLuong)
    {
        this.hoTen = hoTen;
        this.namSinh = namSinh;
        ChieuCao = chieuCao;
        TrongLuong = trongLuong;
    }

    public string HoTen
    {
        get { return hoTen; }
    }

    public int NamSinh
    {
        get { return namSinh; }
    }

    public double ChieuCao
    {
        get { return chieuCao; }
        set
        {
            if (value >= 1.2 && value <= 1.8)
                chieuCao = value;
            else
                throw new ArgumentException("Chieu cao phai tu 1.2m den 1.8m");
        }
    }

    public double TrongLuong
    {
        get { return trongLuong; }
        set
        {
            if (value >= 35 && value <= 150)
                trongLuong = value;
            else
                throw new ArgumentException("Trong luong phai tu 35kg den 150kg");
        }
    }

    public int TinhTrangSucKhoe()
    {
        double k = trongLuong / (chieuCao * chieuCao);

        if (k < 19)
            return -1;
        else if (k <= 25)
            return 0;
        else
            return 1;
    }

    public string TrangThai()
    {
        int k = TinhTrangSucKhoe();

        if (k == -1)
            return "Gay om";
        else if (k == 0)
            return "Suc khoe tot";
        else
            return "Beo phi";
    }

    public override string ToString()
    {
        return "Ho ten: " + hoTen +
               "\nNam sinh: " + namSinh +
               "\nChieu cao: " + chieuCao + "m" +
               "\nTrong luong: " + trongLuong + "kg" +
               "\nTinh trang suc khoe: " + TrangThai();
    }

    public static double operator +(NGUOI a, NGUOI b)
    {
        return a.trongLuong + b.trongLuong;
    }

    public static double operator +(NGUOI a, double f)
    {
        return a.trongLuong + f;
    }

    public double CanTangThem()
    {
        double canNangToiThieu = 19 * chieuCao * chieuCao;

        if (trongLuong < canNangToiThieu)
            return canNangToiThieu - trongLuong;

        return 0;
    }
}

class Program
{
    static void Main(string[] args)
    {
        NGUOI[] ds = new NGUOI[5];

        ds[0] = new NGUOI("Nguyen Van A", 2005, 1.7, 55);
        ds[1] = new NGUOI("Tran Van B", 2004, 1.75, 75);
        ds[2] = new NGUOI("Le Van C", 2006, 1.6, 45);
        ds[3] = new NGUOI("Pham Van D", 2003, 1.8, 85);
        ds[4] = new NGUOI("Hoang Van E", 2005, 1.65, 48);

        Console.WriteLine("===== DANH SACH 5 NGUOI =====");

        foreach (NGUOI n in ds)
        {
            Console.WriteLine(n);
            Console.WriteLine("--------------------");
        }

        Console.WriteLine("\n===== NGUOI CAO >= 1.7M VA NANG >= 70KG =====");

        foreach (NGUOI n in ds)
        {
            if (n.ChieuCao >= 1.7 && n.TrongLuong >= 70)
            {
                Console.WriteLine(n);
                Console.WriteLine("--------------------");
            }
        }

        Console.WriteLine("\n===== NGUOI CAN TANG CAN =====");

        foreach (NGUOI n in ds)
        {
            if (n.TinhTrangSucKhoe() == -1)
            {
                Console.WriteLine(n.HoTen +
                    " can tang " +
                    n.CanTangThem().ToString("F2") +
                    " kg");
            }
        }

        Console.WriteLine("\n===== CAC LOAI XE CHO DU 5 NGUOI =====");

        double tongTrongLuong = 0;

        foreach (NGUOI n in ds)
        {
            tongTrongLuong += n.TrongLuong;
        }

        Console.WriteLine("Tong trong luong 5 nguoi: " + tongTrongLuong + "kg");

        int[] xe = { 250, 450, 500, 1000 };

        foreach (int taiTrong in xe)
        {
            if (tongTrongLuong <= taiTrong)
            {
                Console.WriteLine("Xe " + taiTrong + "kg co the cho duoc");
            }
            else
            {
                Console.WriteLine("Xe " + taiTrong + "kg khong cho duoc");
            }
        }

        Console.WriteLine("\n===== THU NGHIEM PHEP CONG =====");

        double tongHaiNguoi = ds[0] + ds[1];
        double tongMotNguoi = ds[0] + 10.5;

        Console.WriteLine("Tong trong luong 2 nguoi: " + tongHaiNguoi);
        Console.WriteLine("Trong luong nguoi A + 10.5kg: " + tongMotNguoi);
    }
}
