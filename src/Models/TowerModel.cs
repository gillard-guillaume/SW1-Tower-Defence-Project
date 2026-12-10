using System;

namespace TowerDefence.Models;

public enum TargetType {Ground, Aerial, Both, Changeable}

public class TowerModel : IGameEntityModel
{
    public Guid Id {get;}
    public string Name {get;}
    public int Level {get; private set;}
    public int MaxLevel {get;}
    public TargetType Type{get;}
    public int Health {get; private set;}
    public int MaxHealth {get;}
    public int Damage {get; private set;}
    public int Refund{get;}

    public TowerModel(string name, int level, TargetType type)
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
        Refund = RefundLevel(level);    
    }

    private int HealthLevel(int level)
    {
        return level;
    }
    private int DamageLevel(int level)
    {
        return level;
    }
    private int RefundLevel(int level)
    {
        return level;
    }
    private void Upgrade()
    {
        if (Level >= MaxLevel) throw new ArgumentOutOfRangeException(nameof(Level), "Level cannot exceed MaxLevel");
        Level++;
    }
}