namespace TowerDefence.Models.Game;

public class HomeBaseModel : BuildingModel
{
    public HomeBaseModel(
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
