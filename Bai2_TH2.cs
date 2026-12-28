
using System;

class PS
{
 
    private int tu;
    private int mau;

    public PS()
    {
        tu = 0;
        mau = 1;
    }

  
    public PS(int a, int b)
    {
        if (b == 0)
            throw new ArgumentException("Mau so khong duoc bang 0!");

        tu = a;
        mau = b;
        chuanHoa();
    }

  
    public PS(PS p)
    {
        tu = p.tu;
        mau = p.mau;
    }

  
    private int UCLN(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            int r = a % b;
            a = b;
            b = r;
        }

        return a;
    }

  
    public void chuanHoa()
    {
        int u = UCLN(tu, mau);

        tu = tu / u;
        mau = mau / u;

       
        if (mau < 0)
        {
            tu = -tu;
            mau = -mau;
        }
    }

    
    public PS cong(PS p)
    {
        int a = tu * p.mau + mau * p.tu;
        int b = mau * p.mau;

        return new PS(a, b);
    }

    
    public PS tru(PS p)
    {
        int a = tu * p.mau - mau * p.tu;
        int b = mau * p.mau;

        return new PS(a, b);
    }

   
    public PS nhan(PS p)
    {
        int a = tu * p.tu;
        int b = mau * p.mau;

        return new PS(a, b);
    }

    
    public PS chia(PS p)
    {
        if (p.tu == 0)
            throw new DivideByZeroException(
                "Khong the chia cho phan so 0!");

        int a = tu * p.mau;
        int b = mau * p.tu;

        return new PS(a, b);
    }

   
    private int soSanh(PS p)
    {
        long a = (long)tu * p.mau;
        long b = (long)p.tu * mau;

        if (a > b)
            return 1;

        if (a < b)
            return -1;

        return 0;
    }

    
    public bool bangNhau(PS p)
    {
        return soSanh(p) == 0;
    }

    
    public void inPS()
    {
        Console.WriteLine(tu + "/" + mau);
    }
}

class Program
{
    static void Main(string[] args)
    {
       
        PS p1 = new PS(2, 4);
        PS p2 = new PS(1, 3);

        Console.Write("Phan so thu nhat: ");
        p1.inPS();

        Console.Write("Phan so thu hai: ");
        p2.inPS();

       
        Console.Write("Tong: ");
        PS tong = p1.cong(p2);
        tong.inPS();

        
        Console.Write("Hieu: ");
        PS hieu = p1.tru(p2);
        hieu.inPS();

        
        Console.Write("Tich: ");
        PS tich = p1.nhan(p2);
        tich.inPS();

        Console.Write("Thuong: ");
        PS thuong = p1.chia(p2);
        thuong.inPS();

       
        Console.Write("Hai phan so bang nhau: ");
        Console.WriteLine(p1.bangNhau(p2));

   
        PS p3 = new PS(p1);

        Console.Write("Phan so sao chep: ");
        p3.inPS();

        Console.ReadKey();
    }
}
