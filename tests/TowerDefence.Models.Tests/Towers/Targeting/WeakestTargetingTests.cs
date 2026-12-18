using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Towers.Targeting;

public class WeakestTargetingTests
{
    [Fact]
    public void SelectTarget_TwoEnemies_ReturnsLowestHealth()
    {
        // Arrange: one enemy with 3 health, one with 10
        var strategy = new WeakestTargeting();
        var weak = new EnemyModel(maxHealth: 3, speed: 1, route: [new(2, 0), new(9, 0)]);
        var strong = new EnemyModel(maxHealth: 10, speed: 1, route: [new(1, 0), new(9, 0)]);

        // Act
        EnemyModel? target = strategy.SelectTarget(
            towerPosition: new(0, 0),
            candidates: [strong, weak]
        );

        // Assert
        Assert.Same(weak, target);
    }
}
