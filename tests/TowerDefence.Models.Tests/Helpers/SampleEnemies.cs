using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Tests.Helpers;

// Ready-made enemies for tests: pass only the values that matter
public static class SampleEnemies
{
    // Builds an enemy standing at (x, 0), its route heading toward (9, 0)
    public static EnemyModel At(
        double x = 0,
        int maxHealth = 10,
        double speed = 1,
        bool isFlying = false,
        int bounty = 0,
        int damageToBase = 1,
        double damageResistance = 0
    ) =>
        new(
            speed: speed,
            route: [new(x, 0), new(9, 0)],
            isFlying: isFlying,
            maxHealth: maxHealth,
            bounty: bounty,
            damageToBase: damageToBase,
            damageResistance: damageResistance
        );

    // Builds an enemy following the given route, starting on its first point
    public static EnemyModel OnRoute(
        IReadOnlyList<Position> route,
        int maxHealth = 10,
        double speed = 1,
        bool isFlying = false,
        int bounty = 0,
        int damageToBase = 1
    ) =>
        new(
            speed: speed,
            route: route,
            isFlying: isFlying,
            maxHealth: maxHealth,
            bounty: bounty,
            damageToBase: damageToBase
        );
}
