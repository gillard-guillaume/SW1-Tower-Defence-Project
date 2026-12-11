using System;

namespace TowerDefence.Models;

public class TowerModel : BuildingModel
{
    public int Refund => CalculateRefund(Level);

    public TowerModel(
        string name,
        int maxLevel,
        int level,
        int maxHealth,
        int maxDamage,
        TargetType targetType,
        TargetStrategy targetStrategy,
        AttackType attackType
    )
        : base(
            name,
            maxLevel,
            level,
            maxHealth,
            maxDamage,
            targetType,
            false,
            targetStrategy,
            attackType
        ) { }

    private int CalculateRefund(int level)
    {
        return level;
    }
}
