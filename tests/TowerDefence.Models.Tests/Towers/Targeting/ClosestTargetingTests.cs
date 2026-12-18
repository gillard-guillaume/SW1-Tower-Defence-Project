using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Towers.Targeting;

public class ClosestTargetingTests
{
    [Fact]
    public void SelectTarget_TwoEnemies_ReturnsClosest()
    {
        // Arrange: tower at (0, 0), one enemy 1 tiles away and one 3 tile away
        var strategy = new ClosestTargeting();
        var near = new EnemyModel(maxHealth: 10, speed: 1, route: [new(1, 0), new(9, 0)]);
        var far = new EnemyModel(maxHealth: 10, speed: 1, route: [new(3, 0), new(9, 0)]);

        // Act
        EnemyModel? target = strategy.SelectTarget(
            towerPosition: new(0, 0),
            candidates: [far, near]
        );

        // Assert: Same checks it is the very same object, not just an equal one
        Assert.Same(near, target);
    }
}
