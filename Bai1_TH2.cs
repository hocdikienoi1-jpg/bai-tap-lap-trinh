
using System;

class Stack
{
    private int top;
    private int[] s;


    public Stack()
    {
        s = new int[32];
        top = -1;
    }

   
    public bool empty()
    {
        return top == -1;
    }

    
    public bool full()
    {
        return top == s.Length - 1;
    }

    
    public void push(int x)
    {
        if (!full())
        {
            top++;
            s[top] = x;
        }
    }

    public int pop()
    {
        if (empty())
        {
            return -1;
        }

        int x = s[top];
        top--;
        return x;
    }
}


class Hexa
{
    private int n;
    private Stack s;

    public Hexa()
    {
        s = new Stack();
    }

    public void nhap()
    {
        Console.Write("Nhap so he 10: ");
        n = int.Parse(Console.ReadLine());

        while (n < 0)
        {
            Console.Write("Vui long nhap so khong am: ");
            n = int.Parse(Console.ReadLine());
        }
    }


    public void chuyenCoSo()
    {
        int tam = n;

        do
        {
            int du = tam % 16;

            s.push(du);

            tam = tam / 16;

        } while (tam > 0);
    }


    public void hien()
    {
        string hexa = "0123456789ABCDEF";

        Console.Write("So " + n + " trong he 16 la: ");

        while (!s.empty())
        {
            int x = s.pop();

            Console.Write(hexa[x]);
        }

        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Hexa h = new Hexa();

        h.nhap();

        h.chuyenCoSo();

        h.hien();

        Console.ReadKey();
    }
}

