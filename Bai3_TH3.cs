
using System;
using System.Threading;

class Time
{
    private int hour;
    private int minute;
    private int second;

    public int Hour
    {
        get { return hour; }
        set { hour = value; }
    }

    public int Minute
    {
        get { return minute; }
        set { minute = value; }
    }

    public int Second
    {
        get { return second; }
        set { second = value; }
    }

    public Time()
    {
        hour = 0;
        minute = 0;
        second = 0;
    }

    public Time(int h, int m, int s)
    {
        hour = h;
        minute = m;
        second = s;
        normalize();
    }

    public void normalize()
    {
        int total = hour * 3600 + minute * 60 + second;

        total = ((total % 86400) + 86400) % 86400;

        hour = total / 3600;
        minute = (total % 3600) / 60;
        second = total % 60;
    }

    public void advance(int h, int m, int s)
    {
        hour += h;
        minute += m;
        second += s;

        normalize();
    }

    public void reset(int h, int m, int s)
    {
        hour = h;
        minute = m;
        second = s;

        normalize();
    }

    public void print()
    {
        Console.WriteLine("{0:D2}:{1:D2}:{2:D2}", hour, minute, second);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Time t = new Time();

        while (true)
        {
            DateTime now = DateTime.Now;

            t.reset(now.Hour, now.Minute, now.Second);

            Console.SetCursorPosition(0, 0);

            Console.Write("Gio he thong: ");
            t.print();

            Thread.Sleep(1000);
        }
    }
}
