using TowerDefence.Models.Towers;
using TowerDefence.Models.Towers.AttackEffects;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.ViewModels.Tests.Helpers;

// Ready-made towers for tests: pass only the values that matter
public static class SampleTowers
{
    // Builds a tower standing on tile (x, y)
    public static TowerModel At(double x = 0, double y = 0) =>
        new(
            range: 3,
            canTargetFlying: true,
            fireRate: 1,
            targeting: new ClosestTargeting(),
            effect: new DamageEffect(damage: 4),
            position: new(x, y)
        );
}