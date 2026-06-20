// See https://aka.ms/new-console-template for more information
public class Unit
{
    private float health;
    public string Name { get; }
    public float Health => health;

    public Interval Damage { get; }
    
    public float Armor { get; }

    public Unit(string Name)
    {
        this.Name = Name;
        this.health = 100;
        this.Damage = new Interval(10,25);
        this.Armor = 0.6f;
    }

    public float GetRealHealth()
    {
        return Health * (1f + Armor);
    }
    
    public bool SetDamage(float value)
    {
        health = Health - value * Armor;
        return Health <= 0;
    }
}

public struct Interval
{
    
    public Random random;
    public int MinDamage { get; private set; }
    public int MaxDamage { get; private set; }
    
    public int Get => random.Next(MinDamage, MaxDamage);
    
    public Interval(int minDamage, int maxDamage)
    {
        SetDamageParams(minDamage, maxDamage);
        random = new Random();
    }

    public void SetDamageParams(int minDamage, int maxDamage)
    {
        if (minDamage > maxDamage)
        {
            int temp = minDamage;
            minDamage = maxDamage;
            maxDamage = temp;
            Console.WriteLine("неккоректные данные");
        }

        if (minDamage < 0)
        {
            minDamage = 0;
            Console.WriteLine("неккоректные данные");
            
        }
        
        if (maxDamage < 0)
        {
            maxDamage = 0;
            Console.WriteLine("неккоректные данные");
        }
        
        if (minDamage == maxDamage)
        {
            maxDamage += 10;
            Console.WriteLine("неккоректные данные");
        }

        MinDamage = minDamage;
        MaxDamage = maxDamage;
    }

    public int GetDamage()
    {
        return (MinDamage + MaxDamage) / 2;
    }
}


class Weapon
{
    public string Name { get; }
    
    public Interval Interval { get; }

    public Weapon(string Name, int minDamage, int maxDamage)
    {
        this.Name = Name;
        this.Interval = new Interval(minDamage, maxDamage);
    }
}

struct Room
{
    public Unit Unit;
    public Weapon Weapon;

    public Room(Unit unit, Weapon weapon)
    {
        Unit = unit;
        Weapon = weapon;
    }
}

class Dungeon
{
    public Room[]  Rooms;

    public Dungeon()
    {
        Rooms = new Room[3];
        Rooms[0] = new Room(new Unit("Loh"), new Weapon("Weapon's loh",10,67));
        Rooms[1] = new Room(new Unit("plov"), new Weapon("Weapon's plov",9,19));
        Rooms[2] = new Room(new Unit("yuri"), new Weapon("Weapon's yuri",10,67));
    }

    public void ShowRooms()
    {
        for (int i = 0; i < Rooms.Length; i++)
        {
            var room = Rooms[i];
            Console.WriteLine("Unit of room" + room.Unit);
            Console.WriteLine("Weapon of room" + room.Weapon);
        }
    }
}