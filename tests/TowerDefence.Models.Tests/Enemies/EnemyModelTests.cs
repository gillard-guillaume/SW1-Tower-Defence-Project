using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Tests.Enemies;

// Test names follow Method_Scenario_ExpectedBehavior:
//   Method           = the method under test (TakeDamage)
//   Scenario         = the situation being tested (HealthReachesZero)
//   ExpectedBehavior = the expected result (IsDead)
// A failing test's name alone tells what is broken.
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

    [Fact]
    public void TakeDamage_HealthReachesZero_IsDead()
    {
        // Arrange
        var enemy = new EnemyModel(maxHealth: 3);

        // Act
        enemy.TakeDamage(3);

        // Assert
        Assert.True(enemy.IsDead);
    }

    [Fact]
    public void TakeDamage_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var enemy = new EnemyModel(maxHealth: 10);

        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => enemy.TakeDamage(-5));
    }
}
