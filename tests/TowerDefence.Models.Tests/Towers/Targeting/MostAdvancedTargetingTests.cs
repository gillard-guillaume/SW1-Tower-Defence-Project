using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Towers.Targeting;

public class MostAdvancedTargetingTests
{
    [Fact]
    public void SelectTarget_TwoEnemies_ReturnsClosestToBase()
    {
        // Arrange: same speed, but the advanced one starts closer to its base
        var strategy = new MostAdvancedTargeting();
        var advanced = new EnemyModel(maxHealth: 10, speed: 1, route: [new(8, 0), new(9, 0)]);
        var behind = new EnemyModel(maxHealth: 10, speed: 1, route: [new(1, 0), new(9, 0)]);

        // Act
        EnemyModel? target = strategy.SelectTarget(
            towerPosition: new(0, 0),
            candidates: [behind, advanced]
        );

        // Assert
        Assert.Same(advanced, target);
    }
}
