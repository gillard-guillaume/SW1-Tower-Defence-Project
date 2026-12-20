using TowerDefence.Models.Tests.Helpers;
using TowerDefence.Models.Towers;

namespace TowerDefence.Models.Tests.Towers;

public class TowerFactoryTests
{
    [Fact]
    public void Create_DamageTower_ShootsWithItsFirstLevel()
    {
        // Arrange: a tower dealing 4 damage, an enemy in range
        var towerStats = new TowerStats(
            Name: "archer",
            CanTargetFlyingEnemies: true,
            AttackEffect: "damage",
            Levels: [new TowerLevel(Cost: 50, Range: 3, FireRate: 1, Damage: 4)]
        );
        var enemy = SampleEnemies.At(x: 1);
        var tower = TowerFactory.Create(towerStats, new(0, 0));

        // Act
        tower.Update(0.1, [enemy]);

        // Assert
        Assert.Equal(6, enemy.Health);
    }
}
