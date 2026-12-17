using System;

namespace TowerDefence.Models;

public enum TargetType
{
    Ground,
    Aerial,
    Both,
}

public enum TargetStrategy
{
    First,
    Last,
    Weakest,
    Strongest,
    MostDamaging,
}

public enum AttackType
{
    SingleTarget,
    Area,
}

public abstract class BuildingModel : GameEntityModel
{
    public TargetType TargetType { get; protected set; }
    public bool CanChangeTargetType { get; init; }
    public TargetStrategy TargetStrategy { get; protected set; }
    public AttackType AttackType { get; protected set; }
    public int UpgradeCost => CalculateUpgradeCost();

    protected BuildingModel(
        string name,
        int maxLevel,
        int level,
        int maxHealth,
        int maxDamage,
        TargetType targetType,
        bool canChangeTargetType,
        TargetStrategy targetStrategy,
        AttackType attackType
    )
        : base(name, maxLevel, level, maxHealth, maxDamage)
    {
        TargetType = Enum.IsDefined(targetType)
            ? targetType
            : throw new ArgumentOutOfRangeException("Invalid TargetType :", nameof(targetType));

        CanChangeTargetType = canChangeTargetType;
        TargetStrategy = Enum.IsDefined(targetStrategy)
            ? targetStrategy
            : throw new ArgumentOutOfRangeException(
                "Invalid TargetStrategy :",
                nameof(targetStrategy)
            );
        AttackType = Enum.IsDefined(attackType)
            ? attackType
            : throw new ArgumentOutOfRangeException("Invalid AttackType :", nameof(attackType));
    }

    private int CalculateUpgradeCost()
    {
        return 100 * Level;
    }

    public void Upgrade()
    {
        if (Level >= MaxLevel)
            throw new InvalidOperationException("Building level is already maxed out");

        Level++;
    }
}
