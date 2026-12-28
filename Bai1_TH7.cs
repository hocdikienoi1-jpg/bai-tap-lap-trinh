using System;
using System.Runtime.InteropServices;
abstract class NguoiLaoDong
{
    public string HoTen;
    public double LuongCoBan;
    public virtual void Nhap()
    {
        Console.WriteLine("Nhap Ho ten: " + HoTen);
        HoTen = Console.ReadLine();
        Console.WriteLine("Nhap Luong Co Ban: " + LuongCoBan);
        LuongCoBan = double.Parse(Console.ReadLine());
    }
    public abstract double TinhThuNhap();
    public virtual void Xuat()
    {
        Console.Write("Ho ten: " + HoTen);
        Console.Write("Luong co ban: " + LuongCoBan);
    }
}
class NhanVien:NguoiLaoDong
{
    public string PhongBan;
    public override void Nhap()
    {
        base.Nhap();
        Console.WriteLine("Nhap phong ban: ");
        PhongBan = Console.ReadLine();
    }
    public override double TinhThuNhap()
    {
        return LuongCoBan * 500;
    }
    public override void Xuat()
    {
        base.Xuat();
        Console.Write("Phong Ban" + PhongBan);
    }
}
class NguoiQuanLy : NguoiLaoDong
{
    public string ChucDanh;
    public double PhuCapTrachNhiem;
    public override void Nhap()
    {
        base.Nhap();
        Console.WriteLine("Nhap chuc danh: " + ChucDanh);
        ChucDanh = Console.ReadLine();
        Console.WriteLine("Nhap phu cap trach nhiem: " + PhuCapTrachNhiem);
        PhuCapTrachNhiem = double.Parse(Console.ReadLine());
    }
    public override double TinhThuNhap()
    {
        return LuongCoBan * 500 + PhuCapTrachNhiem;
    }
    public override void Xuat()
    {
        base.Xuat();
        Console.Write("Chuc Danh: " + ChucDanh);
        Console.Write("Phu cap trach nhiem: " + PhuCapTrachNhiem);
    }
}
class Apss
{
    static void Main(string[] args)
    {
        List<NguoiLaoDong> ds = new List<NguoiLaoDong >();
        Console.WriteLine("N")
       
       
    }
}
