using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Tests.Helpers;

public static class SampleEnemyStats
{
    public static EnemyStats Create(
        string name = "runner",
        double speed = 1,
        int maxHealth = 10,
        int bounty = 0,
        int damageToBase = 1,
        bool isFlying = false
    ) => new(name, speed, maxHealth, bounty, damageToBase, isFlying);
}
