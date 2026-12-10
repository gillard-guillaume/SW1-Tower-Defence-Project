using System;

namespace TowerDefence.Models;

public enum EnemyType {Ground, Aerial}

public class EnemyModel: IGameEntityModel
{
    public Guid Id {get;}
    public string Name {get;}
    public int Level {get; private set;}
    public EnemyType Type{get;}
    public int Health {get; private set;}
    public int MaxHealth {get;}
    public bool IsDead => Health <= 0;
    public int Damage {get; private set;}
    public int Speed {get; private set;}
    public int Bounty{get;}

    public EnemyModel(string name, int level, EnemyType type)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        if (level <= 0)
            throw new ArgumentOutOfRangeException(nameof(level));
        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));
            
        Id = Guid.NewGuid();
        Name = name;
        Level = level;
        Type = type;
        Health = HealthLevel(level);
        MaxHealth = Health;
        Damage = DamageLevel(level);
        Speed = SpeedLevel(level);
        Bounty = BountyLevel(level);    
    }

    private int HealthLevel(int level)
    {
        return level;
    }
    private int DamageLevel(int level)
    {
        return level;
    }
    private int SpeedLevel(int level)
    {
        return level;
    }
    private int BountyLevel(int level)
    {
        return level;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0) throw new ArgumentOutOfRangeException(nameof(damage), "Damage must be strictly positive");
        Health = Math.Max(0, Health - damage);
    }
}