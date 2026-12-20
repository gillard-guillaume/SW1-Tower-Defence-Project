using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Tests.Helpers;

// Ready-made enemies for tests: pass only the values that matter
public static class SampleEnemies
{
    public static EnemyModel At(
        double x = 0,
        int maxHealth = 10,
        double speed = 1,
        bool isFlying = false,
        int bounty = 0,
        int damageToBase = 1,
        double damageResistance = 0,
        double slowResistance = 0
    ) =>
        new(
            speed: speed,
            route: [new(x, 0), new(9, 0)],
            isFlying: isFlying,
            maxHealth: maxHealth,
            bounty: bounty,
            damageToBase: damageToBase,
            damageResistance: damageResistance,
            slowResistance: slowResistance
        );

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
