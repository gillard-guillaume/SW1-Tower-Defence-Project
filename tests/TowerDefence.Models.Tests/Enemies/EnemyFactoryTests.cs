using TowerDefence.Models.Data;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Tests.Helpers;

namespace TowerDefence.Models.Tests.Enemies;

public class EnemyFactoryTests
{
    [Fact]
    public void Create_KnownEnemy_UsesItsStats()
    {
        // Arrange: the stats of a tank, on a small map
        var factory = new EnemyFactory(
            [SampleEnemyStats.Create(name: "tank", maxHealth: 30, bounty: 10, damageToBase: 5)],
            MapLoader.Parse("S#B")
        );

        // Act
        var enemy = factory.Create("tank");

        // Assert
        Assert.Equal(30, enemy.Health);
        Assert.Equal(10, enemy.Bounty);
        Assert.Equal(5, enemy.DamageToBase);
    }
}
