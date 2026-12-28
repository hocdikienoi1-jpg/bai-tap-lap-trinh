using System;
class Diem
{
    private double x;
    private double y;
    public Diem()
    {
        x = 0;
        y = 0;
    }
    public Diem(double x, double y)
    {
        this.x = x;
        this.y = y;
    }
    public void Nhap()
    {
        Console.Write("Nhap hoanh do X: ");
        x = int.Parse(Console.ReadLine());
        Console.Write("Nhap tung do Y: ");
        y = int.Parse(Console.ReadLine());
    }
    public void HienThi()
    {
        Console.WriteLine("Hien thi toa do: {0}, {1}", x , y);
    }
    public double KhoangCach(Diem d)
    {
        double kc = Math.Sqrt(
                Math.Pow(x-d.x,2) + Math.Pow(y-d.y,2)
            );
        return kc;
    }
}
class App
{
    static void Main(string[] args)
    {
        Diem A = new Diem();
        Console.WriteLine("Nhap toa do Diem A");
        A.Nhap();

        Diem B = new Diem();
        Console.WriteLine("Nhap toa do Diem B");
        B.Nhap();

        Console.WriteLine("Toa do diem A");
        A.HienThi();
        Console.WriteLine("Toa do diem B");
        B.HienThi();

        double kc = A.KhoangCach(B);
        Console.WriteLine("Ket qua: " + kc);
    }
}