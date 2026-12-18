using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;

namespace TowerDefence.Models.Tests.Towers;

public class TowerModelTests
{
    [Fact]
    public void Update_EnemyInRange_DamagesIt()
    {
        // Arrange: tower at (0, 0) with range 3, enemy 2 tiles away
        var tower = CreateTower();
        var enemy = CreateEnemyAt(x: 2);

        // Act
        tower.Update(deltaTime: 0.1, enemies: [enemy]);

        // Assert: 10 - 4 = 6
        Assert.Equal(6, enemy.Health);
    }

    [Fact]
    public void Update_EnemyOutOfRange_DoesNotDamageIt()
    {
        // Arrange: tower at (0, 0) with range 3, enemy 5 tiles away
        var tower = CreateTower();
        var enemy = CreateEnemyAt(x: 5);

        // Act
        tower.Update(deltaTime: 0.1, enemies: [enemy]);

        // Assert: health unchanged
        Assert.Equal(10, enemy.Health);
    }

    [Fact]
    public void Update_SecondTickBeforeReload_DoesNotShoot()
    {
        // Arrange: 1 shot per second, enemy in range
        var tower = CreateTower();
        var enemy = CreateEnemyAt(x: 2);

        // Act: two ticks, 0.1 s apart
        tower.Update(deltaTime: 0.1, enemies: [enemy]);
        tower.Update(deltaTime: 0.1, enemies: [enemy]);

        // Assert: only the first tick shot (10 - 4 = 6)
        Assert.Equal(6, enemy.Health);
    }

    // Builds a tower at (0, 0) with range 3, damage 4 and 1 shot per second
    private static TowerModel CreateTower() =>
        new(range: 3, damage: 4, fireRate: 1, position: new(0, 0));

    // Builds an enemy standing at x on the horizontal axis, its route going right
    private static EnemyModel CreateEnemyAt(double x, int maxHealth = 10) =>
        new(maxHealth: maxHealth, speed: 1, route: [new(x, 0), new(9, 0)]);
}
