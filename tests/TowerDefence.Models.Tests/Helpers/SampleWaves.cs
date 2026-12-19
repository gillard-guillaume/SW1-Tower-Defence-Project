using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Tests.Helpers;

public static class SampleWaves
{
    // Builds a wave that spawns a single runner at the given time
    public static Wave OneEnemy(double startTime = 0) =>
        new(
            spawnGroups:
            [
                new SpawnGroup(Enemy: "runner", Count: 1, SpawnInterval: 0, StartTime: startTime),
            ],
            enemyFactory: new SampleEnemyFactory()
        );
}
