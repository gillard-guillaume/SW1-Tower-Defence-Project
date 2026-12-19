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
            groups: [new SpawnGroup(Enemy: "runner", Count: 1, SpawnInterval: 0, StartTime: 2)],
            enemyFactory: new SampleEnemyFactory()
        );

        // Act
        var spawned = wave.Update(deltaTime: 2);

        // Assert
        Assert.Single(spawned);
    }
}
