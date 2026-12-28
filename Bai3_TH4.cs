using System;

class Person
{
    private string hoTen;
    private int namSinh;
    private double[] diem = new double[9];

    public void Nhap()
    {
        Console.Write("Nhap ho ten: ");
        hoTen = Console.ReadLine();

        Console.Write("Nhap nam sinh: ");
        namSinh = int.Parse(Console.ReadLine());

        for (int i = 0; i < 9; i++)
        {
            Console.Write("Nhap diem mon {0}: ", i + 1);
            diem[i] = double.Parse(Console.ReadLine());
        }
    }

    public double TinhTrungBinh()
    {
        double tong = 0;

        for (int i = 0; i < 9; i++)
        {
            tong += diem[i];
        }

        return tong / 9;
    }

    public bool CoMonThiLai()
    {
        for (int i = 0; i < 9; i++)
        {
            if (diem[i] < 5)
                return true;
        }

        return false;
    }

    public bool DuocLamLuanVan()
    {
        return TinhTrungBinh() > 7 && !CoMonThiLai();
    }

    public bool ThiTotNghiep()
    {
        return TinhTrungBinh() <= 7 && !CoMonThiLai();
    }

    public void HienThiMonThiLai()
    {
        Console.WriteLine("Hoc vien: " + hoTen);

        for (int i = 0; i < 9; i++)
        {
            if (diem[i] < 5)
            {
                Console.WriteLine("Mon {0} co diem: {1}", i + 1, diem[i]);
            }
        }
    }

    public void Hien()
    {
        Console.WriteLine("{0} - {1} - Diem TB: {2:F2}",
            hoTen, namSinh, TinhTrungBinh());
    }
}