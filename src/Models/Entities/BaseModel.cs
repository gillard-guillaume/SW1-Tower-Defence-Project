namespace TowerDefence.Models;

public class BaseModel : BuildingModel
{
    public BaseModel(
        string name,
        int maxLevel,
        int level,
        int maxHealth,
        int maxDamage,
        TargetStrategy targetStrategy,
        AttackType attackType
    )
        : base(
            name,
            maxLevel,
            level,
            maxHealth,
            maxDamage,
            TargetType.Both,
            false,
            targetStrategy,
            attackType
        ) { }
}
