
using System;
using System.Collections.Generic;

class HocSinh
{
    public string HoTen { get; set; }
    public double DiemToan { get; }
    public double DiemLy { get; }
    public double DiemHoa { get; }

    public HocSinh(string hoTen, double toan, double ly, double hoa)
    {
        HoTen = hoTen;
        DiemToan = toan;
        DiemLy = ly;
        DiemHoa = hoa;
    }

    public bool ThiLai()
    {
        return DiemToan < 5 || DiemLy < 5 || DiemHoa < 5;
    }

    public void Xuat()
    {
        Console.WriteLine(
            $"{HoTen,-20} {DiemToan,-10} {DiemLy,-10} {DiemHoa,-10}");
    }
}

class QuanLY
{
    private List<HocSinh> danhSach = new List<HocSinh>();

    public void Nhap()
    {
        Console.Write("Nhap so luong hoc sinh: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("\nHoc sinh thu " + (i + 1));

            Console.Write("Ho ten: ");
            string hoTen = Console.ReadLine();

            Console.Write("Diem Toan: ");
            double toan = double.Parse(Console.ReadLine());

            Console.Write("Diem Ly: ");
            double ly = double.Parse(Console.ReadLine());

            Console.Write("Diem Hoa: ");
            double hoa = double.Parse(Console.ReadLine());

            HocSinh hs = new HocSinh(hoTen, toan, ly, hoa);

            danhSach.Add(hs);
        }
    }

    public void HienThiThiLai()
    {
        bool coHocSinh = false;

        Console.WriteLine("\nDANH SACH HOC SINH PHAI THI LAI");

        Console.WriteLine(
            $"{"Ho ten",-20} {"Toan",-10} {"Ly",-10} {"Hoa",-10}");

        foreach (HocSinh hs in danhSach)
        {
            if (hs.ThiLai())
            {
                hs.Xuat();
                coHocSinh = true;
            }
        }

        if (!coHocSinh)
        {
            Console.WriteLine("Khong co hoc sinh nao phai thi lai");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        QuanLY ql = new QuanLY();

        ql.Nhap();

        ql.HienThiThiLai();
    }
}
