using TowerDefence.Models.Towers;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Helpers;

// Ready-made towers for tests: pass only the values that matter
public static class SampleTowers
{
    // Builds a tower standing at (0, 0)
    public static TowerModel AtOrigin(
        double range = 3,
        int damage = 4,
        double fireRate = 1,
        ITargetingStrategy? targeting = null
    ) =>
        new(
            range: range,
            damage: damage,
            fireRate: fireRate,
            position: new(0, 0),
            targeting: targeting ?? new ClosestTargeting()
        );
}
