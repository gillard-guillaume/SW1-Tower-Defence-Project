using TowerDefence.Models.Towers;
using TowerDefence.Models.Towers.AttackEffects;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.ViewModels.Tests.Helpers;

public static class SampleTowers
{
    public static TowerModel At(double x = 0, double y = 0) =>
        new(
            towerStats: new TowerStats(
                Name: "sample",
                CanTargetFlying: true,
                Levels: [new TowerLevel(Cost: 0, Range: 3, FireRate: 1, Effect: "damage")]
            ),
            targetingStrategy: new ClosestTargeting(),
            attackEffect: new DamageEffect(damage: 4),
            position: new(x, y)
        );
}
