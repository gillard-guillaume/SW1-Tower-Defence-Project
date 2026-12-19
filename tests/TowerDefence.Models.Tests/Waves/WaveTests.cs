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

    [Fact]
    public void Update_GroupOfThree_SpawnsOneEnemyPerInterval()
    {
        // Arrange: 3 runners, one every second, from the wave start
        var wave = new Wave(
            spawnGroups:
            [
                new SpawnGroup(Enemy: "runner", Count: 3, SpawnInterval: 1, StartTime: 0),
            ],
            enemyFactory: new SampleEnemyFactory()
        );

        // Act: ticks at 0.5 s, 1.5 s, 2.5 s and 3.5 s
        var first = wave.Update(deltaTime: 0.5);
        var second = wave.Update(deltaTime: 1);
        var third = wave.Update(deltaTime: 1);
        var fourth = wave.Update(deltaTime: 1);

        // Assert: one enemy per tick, then nothing once the 3 are out
        Assert.Single(first);
        Assert.Single(second);
        Assert.Single(third);
        Assert.Empty(fourth);
    }

    [Fact]
    public void Update_SeveralEnemiesDueInOneTick_SpawnsThemAll()
    {
        // Arrange: 3 runners with no interval, all due at the wave start
        var wave = new Wave(
            spawnGroups:
            [
                new SpawnGroup(Enemy: "runner", Count: 3, SpawnInterval: 0, StartTime: 0),
            ],
            enemyFactory: new SampleEnemyFactory()
        );

        // Act
        var spawned = wave.Update(deltaTime: 1);

        // Assert
        Assert.Equal(3, spawned.Count);
    }

    [Fact]
    public void Update_OverlappingGroups_SpawnsFromBothGroups()
    {
        // Arrange: runners at 0 s, 1 s and 2 s, a tank starting at 1 s while the runners are still coming
        var wave = new Wave(
            spawnGroups:
            [
                new SpawnGroup(Enemy: "runner", Count: 3, SpawnInterval: 1, StartTime: 0),
                new SpawnGroup(Enemy: "tank", Count: 1, SpawnInterval: 0, StartTime: 1),
            ],
            enemyFactory: new SampleEnemyFactory()
        );
        wave.Update(deltaTime: 0.5);

        // Act: at 1.5 s, the second runner and the tank are both due
        var spawned = wave.Update(deltaTime: 1);

        // Assert
        Assert.Equal(2, spawned.Count);
    }

    [Fact]
    public void Update_LastEnemySpawned_HasSpawnedAllEnemies()
    {
        // Arrange: 2 runners at 0 s and 1 s
        var wave = new Wave(
            spawnGroups:
            [
                new SpawnGroup(Enemy: "runner", Count: 2, SpawnInterval: 1, StartTime: 0),
            ],
            enemyFactory: new SampleEnemyFactory()
        );
        wave.Update(deltaTime: 0.5);
        Assert.False(wave.HasSpawnedAllEnemies);

        // Act: at 1.5 s, the second runner spawns
        wave.Update(deltaTime: 1);

        // Assert
        Assert.True(wave.HasSpawnedAllEnemies);
    }
}
