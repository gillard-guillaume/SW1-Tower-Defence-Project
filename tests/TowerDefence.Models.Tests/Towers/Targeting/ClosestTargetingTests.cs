using TowerDefence.Models.Enemies;
using TowerDefence.Models.Tests.Helpers;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Towers.Targeting;

public class ClosestTargetingTests
{
    [Fact]
    public void SelectTarget_TwoEnemies_ReturnsClosest()
    {
        // Arrange: tower at (0, 0), one enemy 1 tile away and one 3 tiles away
        var strategy = new ClosestTargeting();
        var near = SampleEnemies.At(x: 1);
        var far = SampleEnemies.At(x: 3);

        // Act
        EnemyModel? target = strategy.SelectTarget(
            towerPosition: new(0, 0),
            candidates: [far, near]
        );

        // Assert: Same checks it is the near enemy itself, not a copy that looks like it
        Assert.Same(near, target);
    }
}
