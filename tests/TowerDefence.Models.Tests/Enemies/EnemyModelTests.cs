using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Tests.Enemies;

public class EnemyModelTests
{
    // [Fact] marks this method as a test: xUnit finds and runs it.
    // A Fact takes no parameters and must always pass.
    [Fact]
    public void TakeDamage_PositiveAmount_ReducesHealth()
    {
        // Arrange: prepare what the test needs, here an enemy with 10 health
        var enemy = new EnemyModel(maxHealth: 10);

        // Act: do the one action under test
        enemy.TakeDamage(3);

        // Assert: check the result (expected value first, actual value second)
        Assert.Equal(7, enemy.Health);
    }

    [Fact]
    public void TakeDamage_AmountGreaterThanHealth_HealthStopsAtZero()
    {
        // Arrange
        var enemy = new EnemyModel(maxHealth: 2);

        // Act
        enemy.TakeDamage(5);

        // Assert
        Assert.Equal(0, enemy.Health);
    }
}
