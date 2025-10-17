using System;

// задание 1
class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public bool Available { get; set; }

    public Book()
    {
        Title = "unknown";
        Author = "unknown";
        Year = 0;
        Available = false;
    }

    public Book(string title, string author, int year, bool avail)
    {
        Title = title;
        Author = author;
        Year = year;
        Available = avail;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"название: {Title},\nавтор: {Author},\nгод: {Year},\nДоступна: {(Available ? "да" : "нет")}\n");
    }
}

// задание 2
class BankAccount
{
    public string AccNum { get; set; }
    private decimal _Balance;

    public BankAccount(string accNum)
    {
        this.AccNum = accNum;
        this._Balance = 0;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            this._Balance += amount;
        }
        else Console.WriteLine("сумма должна быть положительной");
    }

    public void Withdraw(decimal amount)
    {
        if (amount > 0)
        {
            if (this._Balance >= amount)
            {
                this._Balance -= amount;
            }
            else Console.WriteLine("недостаточно для снятия");
        }
        else Console.WriteLine("сумма должна быть положительной");
    }

    public void PrintBalance()
    {
        Console.WriteLine($"текущий баланс: {this._Balance}");
    }
}

// задание 3
class Car
{
    public string Model { get; set; }
    public int Speed { get; private set; }
    public int MaxSpeed { get; private set; }

    public Car(string model, int maxSpeed)
    {
        this.Model = model;
        this.MaxSpeed = maxSpeed;
        this.Speed = 0;
    }

    public void Accelerate(int delta)
    {
        if (delta > 0)
        {
            this.Speed += delta;
            if (this.Speed > this.MaxSpeed)
            {
                this.Speed = this.MaxSpeed;
            }
        }
    }

    public void Brake()
    {
        this.Speed = 0;
    }
}

// задание 4
class Dice
{
    private int _sides;
    private Random _random;

    public Dice(int sides = 6)
    {
        _sides = sides;
        _random = new Random();
    }
    public int Roll()
    {
        return _random.Next(1, _sides + 1);
    }
}

// задание 5
class Character
{
    public int Health { get; private set; }
    public int Mana { get; private set; }

    public Character(int health, int mana)
    {
        Health = health;
        Mana = mana;
    }

    public void Attack()
    {
        Console.WriteLine("персонаж атакует");
    }
}

class Program
{
    static void Main()
    {
        Book book1 = new Book();
        Book book2 = new Book("война и мир", "толстой", 1869, true);

        book1.PrintInfo();
        book2.PrintInfo();

        BankAccount account = new BankAccount("123456");
        account.Deposit(1000);
        account.Withdraw(700);
        account.PrintBalance();

        Car car = new Car("BMW", 140);

        car.Accelerate(100);
        Console.WriteLine($"модель: {car.Model}, скорость: {car.Speed} км/ч");
        car.Brake();

        Dice dice = new Dice(6);
        Dice dice1 = new Dice(12);

        int[] res = new int[3];
        int[] res1 = new int[3];

        for (int i = 0; i < 3; i++)
        {
            res[i] = dice.Roll();
            res1[i] = dice1.Roll();
        }
        Console.WriteLine($"6 грань: {res[0]}, {res[1]}, {res[2]}");
        Console.WriteLine($"12 грань: {res1[0]}, {res1[1]}, {res1[2]}");

        Character warrior = new Character(100, 50);
        Character mage = new Character(80, 170);
        Character archer = new Character(110, 85);
        warrior.Attack();
        mage.Attack();
        archer.Attack();
    }
}