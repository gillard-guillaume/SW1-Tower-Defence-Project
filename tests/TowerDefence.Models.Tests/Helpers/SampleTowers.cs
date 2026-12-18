using TowerDefence.Models.Towers;
using TowerDefence.Models.Towers.AttackEffects;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Helpers;

// Ready-made towers for tests: pass only the values that matter
public static class SampleTowers
{
    // Builds a tower standing at (0, 0)
    public static TowerModel AtOrigin(
        double range = 3,
        bool canTargetFlying = true,
        double fireRate = 1,
        ITargetingStrategy? targeting = null,
        IAttackEffect? effect = null
    ) =>
        new(
            range: range,
            canTargetFlying: canTargetFlying,
            fireRate: fireRate,
            targeting: targeting ?? new ClosestTargeting(),
            effect: effect ?? new DamageEffect(damage: 4),
            position: new(0, 0)
        );
}
