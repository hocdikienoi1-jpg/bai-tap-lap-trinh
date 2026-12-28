
using System;

class MaTran
{

    private int sh;
    private int sc;
    private double[,] a;

    public MaTran(int sh, int sc)
    {
        this.sh = sh;
        this.sc = sc;
        a = new double[sh, sc];
    }

    public void nhap()
    {
        for (int i = 0; i < sh; i++)
        {
            for (int j = 0; j < sc; j++)
            {
                Console.Write("a[" + i + "," + j + "] = ");
                a[i, j] = double.Parse(Console.ReadLine());
            }
        }
    }

    public void print()
    {
        for (int i = 0; i < sh; i++)
        {
            for (int j = 0; j < sc; j++)
            {
                Console.Write(a[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }

    public bool tuongThich(MaTran b)
    {
        return sh == b.sh && sc == b.sc;
    }

    public MaTran cong(MaTran b)
    {
        if (!tuongThich(b))
        {
            Console.WriteLine("Hai ma tran khong tuong thich!");
            return null;
        }

        MaTran c = new MaTran(sh, sc);

        for (int i = 0; i < sh; i++)
        {
            for (int j = 0; j < sc; j++)
            {
                c.a[i, j] = a[i, j] + b.a[i, j];
            }
        }

        return c;
    }

    public MaTran hieu(MaTran b)
    {
        if (!tuongThich(b))
        {
            Console.WriteLine("Hai ma tran khong tuong thich!");
            return null;
        }

        MaTran c = new MaTran(sh, sc);

        for (int i = 0; i < sh; i++)
        {
            for (int j = 0; j < sc; j++)
            {
                c.a[i, j] = a[i, j] - b.a[i, j];
            }
        }

        return c;
    }

  
    public MaTran doiDau()
    {
        MaTran c = new MaTran(sh, sc);

        for (int i = 0; i < sh; i++)
        {
            for (int j = 0; j < sc; j++)
            {
                c.a[i, j] = -a[i, j];
            }
        }

        return c;
    }

    public MaTran chuyenVi()
    {
        MaTran c = new MaTran(sc, sh);

        for (int i = 0; i < sh; i++)
        {
            for (int j = 0; j < sc; j++)
            {
                c.a[j, i] = a[i, j];
            }
        }

        return c;
    }


    public MaTran tich(MaTran b)
    {
        if (sc != b.sh)
        {
            Console.WriteLine("Khong the nhan hai ma tran!");
            return null;
        }

        MaTran c = new MaTran(sh, b.sc);

        for (int i = 0; i < sh; i++)
        {
            for (int j = 0; j < b.sc; j++)
            {
                c.a[i, j] = 0;

                for (int k = 0; k < sc; k++)
                {
                    c.a[i, j] += a[i, k] * b.a[k, j];
                }
            }
        }

        return c;
    }

    public bool maTranVuong()
    {
        return sh == sc;
    }
}

class Program
{
    static void Main(string[] args)
    {
        
        MaTran A = new MaTran(2, 2);
        MaTran B = new MaTran(2, 2);

        Console.WriteLine("Nhap ma tran A:");
        A.nhap();

        Console.WriteLine("Nhap ma tran B:");
        B.nhap();

    
        Console.WriteLine("\nMa tran A:");
        A.print();

        Console.WriteLine("\nMa tran B:");
        B.print();

        Console.WriteLine("\nTong hai ma tran:");
        MaTran tong = A.cong(B);
        if (tong != null)
            tong.print();

        Console.WriteLine("\nHieu hai ma tran:");
        MaTran hieu = A.hieu(B);
        if (hieu != null)
            hieu.print();

        Console.WriteLine("\nMa tran A doi dau:");
        MaTran doi = A.doiDau();
        doi.print();

        Console.WriteLine("\nMa tran A chuyen vi:");
        MaTran cv = A.chuyenVi();
        cv.print();

        Console.WriteLine("\nTich hai ma tran:");
        MaTran tich = A.tich(B);
        if (tich != null)
            tich.print();

        
        Console.WriteLine("\nHai ma tran tuong thich: "
            + A.tuongThich(B));

       
        Console.WriteLine("A la ma tran vuong: "
            + A.maTranVuong());

        Console.ReadKey();
    }
}
