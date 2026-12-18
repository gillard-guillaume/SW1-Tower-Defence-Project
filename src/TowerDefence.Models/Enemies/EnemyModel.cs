using System;
using TowerDefence.Models;

namespace TowerDefence.Models.Enemies;

public enum EnemyType
{
    Ground,
    Aerial,
}

public partial class EnemyModel : GameEntityModel
{
    public EnemyType Type { get; }
    public int Speed { get; private set; }
    public int Bounty { get; }

    public EnemyModel(
        string name,
        int maxLevel,
        int level,
        int maxHealth,
        int maxDamage,
        EnemyType type
    )
        : base(name, maxLevel, level, maxHealth, maxDamage)
    {
        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));
        Speed = SpeedLevel(Level);
        Bounty = BountyLevel(Level);
    }

    private int SpeedLevel(int level)
    {
        return level;
    }

    private int BountyLevel(int level)
    {
        return level;
    }
}
