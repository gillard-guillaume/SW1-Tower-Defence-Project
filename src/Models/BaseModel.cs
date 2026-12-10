using System;

namespace TowerDefence.Models;

public class BaseModel : IGameEntityModel
{
    public Guid Id {get;}
    public string Name {get;}
    public int Level {get; private set;}
    public int MaxHealth {get;}
    public int Health {get; private set;}
    public int Damage {get; private set;}

    public BaseModel(string name, int level)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        if (level <= 0)
            throw new ArgumentOutOfRangeException(nameof(level));
            
        Id = Guid.NewGuid();
        Name = name;
        Level = level;
        Health = HealthLevel(level);
        MaxHealth = Health;
        Damage = DamageLevel(level);
    }

    private int HealthLevel(int level)
    {
        return level;
    }
    private int DamageLevel(int level)
    {
        return level;
    }
}