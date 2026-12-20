using TowerDefence.Models.Towers;
using TowerDefence.Models.Towers.AttackEffects;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Helpers;

public static class SampleTowers
{
    public static TowerModel AtOrigin(
        double range = 3,
        bool canTargetFlyingEnemies = true,
        double fireRate = 1,
        ITargetingStrategy? targetingStrategy = null,
        IAttackEffect? attackEffect = null
    ) =>
        new(
            towerStats: new TowerStats(
                Name: "sample",
                CanTargetFlyingEnemies: canTargetFlyingEnemies,
                AttackEffect: "damage",
                Levels: [new TowerLevel(Cost: 0, Range: range, FireRate: fireRate)]
            ),
            targetingStrategy: targetingStrategy ?? new ClosestTargeting(),
            attackEffect: attackEffect ?? new DamageEffect(damage: 4),
            position: new(0, 0)
        );
}
