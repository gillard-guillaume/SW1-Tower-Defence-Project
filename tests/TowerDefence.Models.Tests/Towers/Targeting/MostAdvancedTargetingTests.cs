using TowerDefence.Models.Enemies;
using TowerDefence.Models.Tests.Helpers;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Towers.Targeting;

public class MostAdvancedTargetingTests
{
    [Fact]
    public void SelectTarget_TwoEnemies_ReturnsClosestToBase()
    {
        // Arrange: both routes end at (9, 0), the advanced one is 1 tile away from it
        var strategy = new MostAdvancedTargeting();
        var advanced = SampleEnemies.At(x: 8);
        var behind = SampleEnemies.At(x: 1);

        // Act
        EnemyModel? target = strategy.SelectTarget(
            towerPosition: new(0, 0),
            candidates: [behind, advanced]
        );

        // Assert
        Assert.Same(advanced, target);
    }
}
