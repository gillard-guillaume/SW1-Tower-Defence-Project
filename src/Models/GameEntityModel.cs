using System;
using System.Linq;

namespace TowerDefence.Models;

public abstract partial class GameEntityModel
{
    public Guid Id { get; }
    public string Name { get; }
    public int MaxLevel { get; }
    public int Level { get; protected set; }
    public int MaxHealth { get; }
    public int Health { get; protected set; }
    public bool IsDestroyed => Health <= 0;
    public int MaxDamage { get; protected set; }
    public int Damage { get; protected set; }
    public int DamageFrequency { get; protected set; }

    protected GameEntityModel(string name, int maxLevel, int level, int maxHealth, int maxDamage)
    {
        Id = Guid.NewGuid();
        Name = !string.IsNullOrWhiteSpace(name)
            ? name
            : throw new ArgumentException("Name cannot be empty :", nameof(name));
        MaxLevel = int.IsPositive(maxLevel)
            ? maxLevel
            : throw new ArgumentOutOfRangeException(
                "MaxLevel must be positive :",
                nameof(maxLevel)
            );
        Level = Enumerable.Range(1, MaxLevel).Contains(level)
            ? level
            : throw new ArgumentOutOfRangeException(
                "Level must be postive and smaller than MaxLevel :",
                nameof(level)
            );
        MaxHealth = int.IsPositive(maxHealth)
            ? maxHealth
            : throw new ArgumentOutOfRangeException(
                "MaxHealth must be positive :",
                nameof(maxHealth)
            );
        Health = HealthLevel(Level);
        MaxDamage = int.IsPositive(maxDamage)
            ? maxDamage
            : throw new ArgumentOutOfRangeException(
                "MaxDamage must be positive :",
                nameof(maxDamage)
            );
    }

    private int HealthLevel(int level)
    {
        return level;
    }
}
