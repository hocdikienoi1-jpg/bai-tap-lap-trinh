
using System;

abstract class DaySo
{
    protected int[] a;
    protected int n;

    public DaySo()
    {
        Console.Write("Nhap so phan tu: ");
        n = int.Parse(Console.ReadLine());

        a = new int[n];
    }

    public void Nhap()
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write("a[" + i + "] = ");
            a[i] = int.Parse(Console.ReadLine());
        }
    }

    public void Hien()
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write(a[i] + " ");
        }

        Console.WriteLine();
    }

    public abstract void Sort();
}

class BubbleSort : DaySo
{
    public override void Sort()
    {
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (a[j] > a[j + 1])
                {
                    int temp = a[j];
                    a[j] = a[j + 1];
                    a[j + 1] = temp;
                }
            }
        }
    }
}

class SelectionSort : DaySo
{
    public override void Sort()
    {
        for (int i = 0; i < n - 1; i++)
        {
            int min = i;

            for (int j = i + 1; j < n; j++)
            {
                if (a[j] < a[min])
                {
                    min = j;
                }
            }

            int temp = a[i];
            a[i] = a[min];
            a[min] = temp;
        }
    }
}

class InsertSort : DaySo
{
    public override void Sort()
    {
        for (int i = 1; i < n; i++)
        {
            int x = a[i];
            int j = i - 1;

            while (j >= 0 && a[j] > x)
            {
                a[j + 1] = a[j];
                j--;
            }

            a[j + 1] = x;
        }
    }
}

class QuickSort : DaySo
{
    private void Quick(int left, int right)
    {
        int i = left;
        int j = right;
        int pivot = a[(left + right) / 2];

        while (i <= j)
        {
            while (a[i] < pivot)
                i++;

            while (a[j] > pivot)
                j--;

            if (i <= j)
            {
                int temp = a[i];
                a[i] = a[j];
                a[j] = temp;

                i++;
                j--;
            }
        }

        if (left < j)
            Quick(left, j);

        if (i < right)
            Quick(i, right);
    }

    public override void Sort()
    {
        Quick(0, n - 1);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== CAC THUAT TOAN SAP XEP =====");
        Console.WriteLine("1. Bubble Sort");
        Console.WriteLine("2. Selection Sort");
        Console.WriteLine("3. Insert Sort");
        Console.WriteLine("4. Quick Sort");

        Console.Write("Chon thuat toan: ");
        int chon = int.Parse(Console.ReadLine());

        DaySo ds;

        if (chon == 1)
            ds = new BubbleSort();
        else if (chon == 2)
            ds = new SelectionSort();
        else if (chon == 3)
            ds = new InsertSort();
        else
            ds = new QuickSort();

        ds.Nhap();

        Console.WriteLine("Day so ban dau:");
        ds.Hien();

        ds.Sort();

        Console.WriteLine("Day so sau khi sap xep:");
        ds.Hien();

        Console.ReadKey();
    }
}
