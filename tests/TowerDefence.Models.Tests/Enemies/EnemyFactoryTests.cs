using TowerDefence.Models.Data;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;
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

    [Fact]
    public void Create_FlyingEnemy_UsesFlyingRoute()
    {
        // Arrange: a winding path that flyers skip
        var factory = new EnemyFactory(
            [SampleEnemyStats.Create(name: "flyer", isFlying: true)],
            MapLoader.Parse(
                """
                S#..
                .#..
                .##B
                """
            )
        );

        // Act
        var enemy = factory.Create("flyer");

        // Assert: the route is private, so check the distance left, straight line (about 3.6) not the 5 tiles of the path
        Assert.Equal(
            new Position(0, 0).DistanceTo(new Position(3, 2)),
            enemy.RemainingDistance,
            precision: 6
        );
    }

    [Fact]
    public void Create_UnknownEnemy_ThrowsArgumentException()
    {
        // Arrange: the factory only knows runners
        var factory = new EnemyFactory(
            [SampleEnemyStats.Create(name: "runner")],
            MapLoader.Parse("S#B")
        );

        // Act + Assert: an enemy kind that has no stats
        Assert.Throws<ArgumentException>(() => factory.Create("troll"));
    }
}
