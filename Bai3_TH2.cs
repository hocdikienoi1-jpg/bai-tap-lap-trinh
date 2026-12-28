
using System;

class Queue
{
   
    private int front;
    private int rear;
    private int[] q;

    
    public Queue(int n)
    {
        q = new int[n];
        front = 0;
        rear = 0;
    }

  
    public bool isEmpty()
    {
        return front == 0;
    }

    
    public bool isFull()
    {
        return rear >= q.Length - 1;
    }

   
    public void push(int x)
    {
        if (isFull())
        {
            Console.WriteLine("Queue da day!");
        }
        else
        {
            q[rear] = x;
            rear++;
        }
    }

    
    public int pop()
    {
        if (isEmpty())
        {
            Console.WriteLine("Queue dang rong!");
            return -1;
        }
        else
        {
            int x = q[front];

            
            for (int i = 0; i < rear - 1; i++)
            {
                q[i] = q[i + 1];
            }

            rear--;

            if (rear == 0)
            {
                front = 0;
            }

            return x;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
       
        Queue q = new Queue(5);

        
        q.push(10);
        q.push(20);
        q.push(30);

       
        Console.WriteLine("Phan tu lay ra: " + q.pop());

        Console.WriteLine("Phan tu lay ra: " + q.pop());

        
        q.push(40);

        Console.WriteLine("Phan tu lay ra: " + q.pop());

        Console.ReadKey();
    }
}
