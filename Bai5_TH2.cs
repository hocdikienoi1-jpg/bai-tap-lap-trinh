
using System;

class Date
{
    private int day;
    private int month;
    private int year;

    public Date(int? day = null, int? month = null, int? year = null)
    {
        DateTime today = DateTime.Now;

        this.day = day ?? today.Day;
        this.month = month ?? today.Month;
        this.year = year ?? today.Year;
    }

    public void Nhap()
    {
        Console.Write("Nhap ngay: ");
        day = int.Parse(Console.ReadLine());

        Console.Write("Nhap thang: ");
        month = int.Parse(Console.ReadLine());

        Console.Write("Nhap nam: ");
        year = int.Parse(Console.ReadLine());

        DateTime kiemTra = new DateTime(year, month, day);
    }

    public void Hien()
    {
        Console.WriteLine("{0:D2}-{1:D2}-{2:D2}", month, day, year % 100);
    }

    public void nextDay()
    {
        DateTime ngay = new DateTime(year, month, day);

        ngay = ngay.AddDays(1);

        day = ngay.Day;
        month = ngay.Month;
        year = ngay.Year;
    }

    public DateTime ChuyenDateTime()
    {
        return new DateTime(year, month, day);
    }

    public int KhoangCach(Date d)
    {
        TimeSpan khoangCach = d.ChuyenDateTime() - ChuyenDateTime();

        return Math.Abs(khoangCach.Days);
    }
}

class Program
{
    static void Main()
    {
        Date batDau = new Date();

        Console.WriteLine("Nhap ngay bat dau:");
        batDau.Nhap();

        Date hienTai = new Date();

        Console.Write("Ngay bat dau: ");
        batDau.Hien();

        Console.Write("Ngay hien tai: ");
        hienTai.Hien();

        Console.WriteLine("Khoang cach: " +
            batDau.KhoangCach(hienTai) + " ngay");

        Console.WriteLine("Ngay tiep theo:");
        batDau.nextDay();
        batDau.Hien();
    }
}
