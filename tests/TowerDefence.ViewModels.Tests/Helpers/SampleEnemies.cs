using TowerDefence.Models.Enemies;

namespace TowerDefence.ViewModels.Tests.Helpers;

// Ready-made enemies for tests: pass only the values that matter
public static class SampleEnemies
{
    // Builds an enemy standing at (x, y), its route heading right along the row
    public static EnemyModel At(double x = 0, double y = 0) =>
        new(
            speed: 1,
            route: [new(x, y), new(x + 6, y)],
            isFlying: false,
            maxHealth: 10,
            bounty: 0,
            damageToBase: 1
        );
}