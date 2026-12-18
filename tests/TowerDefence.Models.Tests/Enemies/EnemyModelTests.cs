using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Tests.Enemies;

// Test names follow Method_Scenario_ExpectedBehavior:
//   Method           = the method under test (TakeDamage)
//   Scenario         = the situation being tested (HealthReachesZero)
//   ExpectedBehavior = the expected result (IsDead)
// A failing test's name alone tells what is broken
public class EnemyModelTests
{
    // [Fact] marks this method as a test: xUnit finds and runs it
    // A Fact takes no parameters and must always pass
    [Fact]
    public void TakeDamage_PositiveAmount_ReducesHealth()
    {
        // Arrange: prepare what the test needs, here an enemy with 10 health
        var enemy = CreateEnemyWithHealth(10);

        // Act: do the one action under test
        enemy.TakeDamage(3);

        // Assert: check the result (expected value first, actual value second)
        Assert.Equal(7, enemy.Health);
    }

    [Fact]
    public void TakeDamage_AmountGreaterThanHealth_HealthStopsAtZero()
    {
        // Arrange
        var enemy = CreateEnemyWithHealth(2);

        // Act
        enemy.TakeDamage(5);

        // Assert
        Assert.Equal(0, enemy.Health);
    }

    [Fact]
    public void TakeDamage_HealthReachesZero_IsDead()
    {
        // Arrange
        var enemy = CreateEnemyWithHealth(3);

        // Act
        enemy.TakeDamage(3);

        // Assert
        Assert.True(enemy.IsDead);
    }

    [Fact]
    public void TakeDamage_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var enemy = CreateEnemyWithHealth(10);

        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => enemy.TakeDamage(-5));
    }

    [Fact]
    public void Move_StraightRoute_AdvancesBySpeedTimesTime()
    {
        // Arrange: speed 1 tile per second, straight route from (0, 0) to (5, 0)
        var enemy = CreateEnemyWithMovement(speed: 1, route: [new(0, 0), new(5, 0)]);

        // Act: 2 seconds pass
        enemy.Move(deltaTime: 2);

        // Assert: 1 tile/s × 2 s = 2 tiles to the right
        Assert.Equal(new Position(2, 0), enemy.Position);
    }

    [Fact]
    public void Move_PastCorner_ContinuesTowardNextPoint()
    {
        // Arrange: route goes right to (2, 0), then down to (2, 5)
        var enemy = CreateEnemyWithMovement(speed: 1, route: [new(0, 0), new(2, 0), new(2, 5)]);

        // Act: 3 seconds = 2 tiles to the corner, then 1 tile down (Y grows downward)
        enemy.Move(deltaTime: 3);

        // Assert
        Assert.Equal(new Position(2, 1), enemy.Position);
    }

    [Fact]
    public void Move_ReachesLastPoint_HasReachedBase()
    {
        // Arrange: base is 2 tiles away
        var enemy = CreateEnemyWithMovement(speed: 1, route: [new(0, 0), new(2, 0)]);

        // Act: 5 seconds, more than enough to arrive
        enemy.Move(deltaTime: 5);

        // Assert
        Assert.True(enemy.HasReachedBase);
    }

    [Fact]
    public void Move_PastCorner_UpdatesRemainingDistance()
    {
        // Arrange: route of 2 + 5 = 7 tiles
        var enemy = CreateEnemyWithMovement(speed: 1, route: [new(0, 0), new(2, 0), new(2, 5)]);

        // Act: 1 tile travelled, now at (1, 0), before the corner
        enemy.Move(deltaTime: 1);

        // Assert: 1 tile to the corner + 5 tiles down = 6
        Assert.Equal(6, enemy.RemainingDistance, precision: 6);
    }

    // Builds an enemy where only health matters for the test
    private static EnemyModel CreateEnemyWithHealth(int maxHealth) =>
        new(maxHealth: maxHealth, speed: 1, route: [new(0, 0), new(5, 0)]);

    // Builds an enemy where only movement matters for the test
    private static EnemyModel CreateEnemyWithMovement(
        double speed,
        IReadOnlyList<Position> route
    ) => new(maxHealth: 10, speed: speed, route: route);
}
