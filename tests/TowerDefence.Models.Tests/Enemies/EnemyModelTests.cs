using TowerDefence.Models.Map;
using TowerDefence.Models.Tests.Helpers;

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
        var enemy = SampleEnemies.At(maxHealth: 10);

        // Act: do the one action under test
        enemy.TakeDamage(3);

        // Assert: check the result (expected value first, actual value second)
        Assert.Equal(7, enemy.Health);
    }

    [Fact]
    public void TakeDamage_AmountGreaterThanHealth_HealthStopsAtZero()
    {
        // Arrange
        var enemy = SampleEnemies.At(maxHealth: 2);

        // Act
        enemy.TakeDamage(5);

        // Assert
        Assert.Equal(0, enemy.Health);
    }

    [Fact]
    public void TakeDamage_HealthReachesZero_IsDead()
    {
        // Arrange
        var enemy = SampleEnemies.At(maxHealth: 3);

        // Act
        enemy.TakeDamage(3);

        // Assert
        Assert.True(enemy.IsDead);
    }

    [Fact]
    public void TakeDamage_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var enemy = SampleEnemies.At(maxHealth: 10);

        // Act + Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => enemy.TakeDamage(-5));
    }

    [Fact]
    public void Move_StraightRoute_AdvancesBySpeedTimesTime()
    {
        // Arrange: speed 1 tile per second, straight route from (0, 0) to (5, 0)
        var enemy = SampleEnemies.OnRoute(route: [new(0, 0), new(5, 0)], speed: 1);

        // Act: 2 seconds pass
        enemy.Move(deltaTime: 2);

        // Assert: 1 tile/s × 2 s = 2 tiles to the right
        Assert.Equal(new Position(2, 0), enemy.Position);
    }

    [Fact]
    public void Move_PastCorner_ContinuesTowardNextPoint()
    {
        // Arrange: route goes right to (2, 0), then down to (2, 5)
        var enemy = SampleEnemies.OnRoute(route: [new(0, 0), new(2, 0), new(2, 5)], speed: 1);

        // Act: 3 seconds = 2 tiles to the corner, then 1 tile down (Y grows downward)
        enemy.Move(deltaTime: 3);

        // Assert
        Assert.Equal(new Position(2, 1), enemy.Position);
    }

    [Fact]
    public void Move_ReachesLastPoint_HasReachedBase()
    {
        // Arrange: base is 2 tiles away
        var enemy = SampleEnemies.OnRoute(route: [new(0, 0), new(2, 0)], speed: 1);

        // Act: 5 seconds, more than enough to arrive
        enemy.Move(deltaTime: 5);

        // Assert
        Assert.True(enemy.HasReachedBase);
    }

    [Fact]
    public void Move_BeforeCorner_RemainingDistanceFollowsRoute()
    {
        // Arrange: route of 2 + 5 = 7 tiles
        var enemy = SampleEnemies.OnRoute(route: [new(0, 0), new(2, 0), new(2, 5)], speed: 1);

        // Act: 1 tile travelled, now at (1, 0), before the corner
        enemy.Move(deltaTime: 1);

        // Assert: 1 tile to the corner + 5 tiles down = 6
        Assert.Equal(6, enemy.RemainingDistance, precision: 6);
    }

    [Fact]
    public void Move_WhileSlowed_AdvancesAtReducedSpeed()
    {
        // Arrange: speed 2, slowed to half speed for 5 seconds
        var enemy = SampleEnemies.OnRoute(route: [new(0, 0), new(9, 0)], speed: 2);
        enemy.SlowDown(speedFactor: 0.5, duration: 5);

        // Act
        enemy.Move(deltaTime: 1);

        // Assert: 2 tiles/s × 0.5 × 1 s = 1 tile
        Assert.Equal(new Position(1, 0), enemy.Position);
    }

    [Fact]
    public void Move_AfterSlowEnds_BackToNormalSpeed()
    {
        // Arrange: speed 2, slowed to half speed for 1 second only
        var enemy = SampleEnemies.OnRoute(route: [new(0, 0), new(9, 0)], speed: 2);
        enemy.SlowDown(speedFactor: 0.5, duration: 1);

        // Act: 1 second slowed, then 1 second at normal speed
        enemy.Move(deltaTime: 1);
        enemy.Move(deltaTime: 1);

        // Assert: 1 tile while slowed + 2 tiles at normal speed = 3
        Assert.Equal(new Position(3, 0), enemy.Position);
    }

    [Fact]
    public void TakeDamage_HalfDamageResistance_LosesHalfTheDamage()
    {
        // Arrange: an armoured enemy that resists half of the damage
        var enemy = SampleEnemies.At(maxHealth: 10, damageResistance: 0.5);

        // Act
        enemy.TakeDamage(4);

        // Assert
        Assert.Equal(8, enemy.Health);
    }

    [Fact]
    public void Move_HalfSlowResistance_SlowedOnlyHalfAsMuch()
    {
        // Arrange: speed 1, slowed to half speed, but resists half of the slow
        var enemy = SampleEnemies.At(speed: 1, slowResistance: 0.5);
        enemy.SlowDown(speedFactor: 0.5, duration: 10);

        // Act
        enemy.Move(1);

        // Assert: three quarters of its speed instead of half
        Assert.Equal(0.75, enemy.Position.X);
    }

    [Fact]
    public void IsSlowed_JustSlowedDown_IsTrue()
    {
        // Arrange
        var enemy = SampleEnemies.At();

        // Act
        enemy.SlowDown(speedFactor: 0.5, duration: 2);

        // Assert
        Assert.True(enemy.IsSlowed);
    }
}
