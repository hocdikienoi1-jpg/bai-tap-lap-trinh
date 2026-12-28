using System;
class Stack
{
    private int top;
    private int[] s;
    public Stack()
    {
        s = new int[20];
        top = -1;
    }
    public Stack(int n)
    {
        s = new int[n];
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
        if (full())
        {
            Console.WriteLine("Stack da day!");
        }
        else
        {
            top++;
            s[top] = x;
        }
    
    }
    public int pop()
    {
        if(empty())
        {
            Console.WriteLine("Stack dang rong!");
            return -1;
        }
        else
        {
            int x = s[top];
            top--;
            return x;
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        Stack st = new Stack(5);
        st.push(10);
        st.push(20);
        st.push(30);
        Console.WriteLine("Phan tu lay ra: " + st.pop());
        Console.WriteLine("Phan tu lay ra: " + st.pop());
        Console.ReadKey();
    }
}
