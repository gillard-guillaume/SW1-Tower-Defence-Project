using TowerDefence.Models.Enemies;
using TowerDefence.Models.Tests.Helpers;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Towers.Targeting;

public class WeakestTargetingTests
{
    [Fact]
    public void SelectTarget_TwoEnemies_ReturnsLowestHealth()
    {
        // Arrange: one enemy with 3 health, one with 10, the weak one is farther
        var strategy = new WeakestTargeting();
        var weak = SampleEnemies.At(x: 2, maxHealth: 3);
        var strong = SampleEnemies.At(x: 1, maxHealth: 10);

        // Act
        EnemyModel? target = strategy.SelectTarget(
            towerPosition: new(0, 0),
            candidates: [strong, weak]
        );

        // Assert
        Assert.Same(weak, target);
    }
}
