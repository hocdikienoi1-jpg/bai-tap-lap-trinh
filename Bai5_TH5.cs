using System;
using System.Collections.Generic;

class Person
{
    public string name;
    public int age;
    public string nationality;

    public Person()
    {
        name = "";
        age = 0;
        nationality = "";
    }

    public Person(string name, int age, string nationality)
    {
        this.name = name;
        this.age = age;
        this.nationality = nationality;
    }

    public virtual void Display()
    {
        Console.WriteLine("Ten: " + name);
        Console.WriteLine("Tuoi: " + age);
        Console.WriteLine("Quoc tich: " + nationality);
    }
}

class Player : Person
{
    public int number;
    public string position;
    public Team team;

    public Player() : base()
    {
        number = 0;
        position = "";
        team = null;
    }

    public Player(string name, int age, string nationality,
                  int number, string position)
        : base(name, age, nationality)
    {
        this.number = number;
        this.position = position;
        team = null;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine("So ao: " + number);
        Console.WriteLine("Vi tri: " + position);
    }
}

class Coach : Person
{
    public int year;

    public Coach() : base()
    {
        year = 0;
    }

    public Coach(string name, int age, string nationality, int year)
        : base(name, age, nationality)
    {
        this.year = year;
    }

    public override void Display()
    {
        base.Display();
        Console.WriteLine("So nam huan luyen: " + year);
    }
}

class Team
{
    public string name;
    public List<Player> listOfPlayer;
    public Coach coach;

    public Team()
    {
        name = "";
        listOfPlayer = new List<Player>();
        coach = null;
    }

    public Team(string name)
    {
        this.name = name;
        listOfPlayer = new List<Player>();
        coach = null;
    }

    public void AddPlayer(Player player)
    {
        listOfPlayer.Add(player);
        player.team = this;
    }

    public void SetCoach(Coach coach)
    {
        this.coach = coach;
    }

    public void Display()
    {
        Console.WriteLine("\n===== THONG TIN DOI BONG =====");
        Console.WriteLine("Ten doi: " + name);

        Console.WriteLine("\n--- Huan luyen vien ---");

        if (coach != null)
        {
            coach.Display();
        }

        Console.WriteLine("\n--- Danh sach cau thu ---");

        foreach (Player player in listOfPlayer)
        {
            player.Display();
            Console.WriteLine("-------------------");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Team team = new Team("Manchester United");

        Coach coach = new Coach(
            "Alex Ferguson", 70, "Scotland", 30
        );

        team.SetCoach(coach);

        Player player1 = new Player(
            "Ronaldo", 25, "Portugal", 7, "Tien dao"
        );

        Player player2 = new Player(
            "Bruno", 28, "Portugal", 8, "Tien ve"
        );

        Player player3 = new Player(
            "De Gea", 30, "Spain", 1, "Thu mon"
        );

        team.AddPlayer(player1);
        team.AddPlayer(player2);
        team.AddPlayer(player3);

        team.Display();

        Console.ReadKey();
    }
}