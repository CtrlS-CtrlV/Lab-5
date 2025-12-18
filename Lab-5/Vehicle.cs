using System;

public abstract class Vehicle
{
    public string Name { get; set; }
    public double Speed { get; set; }
    public int Capacity { get; set; }
    public int CurrentPassengers { get; protected set; }

    public Vehicle(string name, double speed, int capacity)
    {
        Name = name;
        Speed = speed;
        Capacity = capacity;
        CurrentPassengers = 0;
    }

    public abstract void Move(); // Абстрактний метод

    public void Board(int count)
    {
        int canTake = Math.Min(count, Capacity - CurrentPassengers);
        CurrentPassengers += canTake;
        Console.WriteLine($"{Name}: Посадка {canTake} осіб. в салоні: {CurrentPassengers}/{Capacity}");
    }

    public void Alight(int count)
    {
        int canLeave = Math.Min(count, CurrentPassengers);
        CurrentPassengers -= canLeave;
        Console.WriteLine($"{Name}: Висадка {canLeave} осіб. Залишилось: {CurrentPassengers}");
    }
}
public class Bus : Vehicle
{
    public Bus() : base("Автобус", 60, 40) { }
    public override void Move() => Console.WriteLine("🚌 рухається за маршрутом.");
}

public class Train : Vehicle
{
    public Train() : base("Потяг", 120, 500) { }
    public override void Move() => Console.WriteLine("Потяг рухається по колії між містами.");
}