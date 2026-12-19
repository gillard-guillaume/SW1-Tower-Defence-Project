using TowerDefence.Models.Tests.Helpers;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Tests.Waves;

public class WaveTests
{
    [Fact]
    public void Update_AfterStartTime_SpawnsEnemy()
    {
        // Arrange: one runner, 2 seconds after the wave starts
        var wave = new Wave(
            spawnGroups:
            [
                new SpawnGroup(Enemy: "runner", Count: 1, SpawnInterval: 0, StartTime: 2),
            ],
            enemyFactory: new SampleEnemyFactory()
        );

        // Act
        var spawned = wave.Update(deltaTime: 2);

        // Assert
        Assert.Single(spawned);
    }

    [Fact]
    public void Update_BeforeStartTime_SpawnsNothing()
    {
        // Arrange: one runner, 2 seconds after the wave starts
        var wave = new Wave(
            spawnGroups:
            [
                new SpawnGroup(Enemy: "runner", Count: 1, SpawnInterval: 0, StartTime: 2),
            ],
            enemyFactory: new SampleEnemyFactory()
        );

        // Act: only 1 second has passed
        var spawned = wave.Update(deltaTime: 1);

        // Assert
        Assert.Empty(spawned);
    }

    [Fact]
    public void Update_AfterEnemySpawned_DoesNotSpawnItAgain()
    {
        // Arrange: one runner at the wave start, already spawned
        var wave = new Wave(
            spawnGroups:
            [
                new SpawnGroup(Enemy: "runner", Count: 1, SpawnInterval: 0, StartTime: 0),
            ],
            enemyFactory: new SampleEnemyFactory()
        );
        wave.Update(deltaTime: 1);

        // Act: next tick
        var spawned = wave.Update(deltaTime: 1);

        // Assert
        Assert.Empty(spawned);
    }
}
