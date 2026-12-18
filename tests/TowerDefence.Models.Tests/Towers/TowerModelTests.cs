using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Towers;

public class TowerModelTests
{
    [Fact]
    public void Update_EnemyInRange_DamagesIt()
    {
        // Arrange: tower at (0, 0) with range 3, enemy 2 tiles away
        var tower = CreateTower(range: 3, damage: 4);
        var enemy = CreateEnemyAt(x: 2, maxHealth: 10);

        // Act
        tower.Update(deltaTime: 0.1, enemies: [enemy]);

        // Assert: 10 - 4 = 6
        Assert.Equal(6, enemy.Health);
    }

    [Fact]
    public void Update_EnemyOutOfRange_DoesNotDamageIt()
    {
        // Arrange: tower at (0, 0) with range 3, enemy 5 tiles away
        var tower = CreateTower(range: 3);
        var enemy = CreateEnemyAt(x: 5, maxHealth: 10);

        // Act
        tower.Update(deltaTime: 0.1, enemies: [enemy]);

        // Assert: health unchanged
        Assert.Equal(10, enemy.Health);
    }

    [Fact]
    public void Update_SecondTickBeforeReload_DoesNotShoot()
    {
        // Arrange: 1 shot per second, enemy in range
        var tower = CreateTower(damage: 4, fireRate: 1);
        var enemy = CreateEnemyAt(x: 2, maxHealth: 10);

        // Act: two ticks, 0.1 s apart
        tower.Update(deltaTime: 0.1, enemies: [enemy]);
        tower.Update(deltaTime: 0.1, enemies: [enemy]);

        // Assert: only the first tick shot (10 - 4 = 6)
        Assert.Equal(6, enemy.Health);
    }

    [Fact]
    public void Update_WeakestTargeting_ShootsWeakestEnemyInRange()
    {
        // Arrange: both enemies in range, the weak one is second in the list
        var tower = CreateTower(damage: 4, targeting: new WeakestTargeting());
        var weak = CreateEnemyAt(x: 2, maxHealth: 5);
        var strong = CreateEnemyAt(x: 1, maxHealth: 10);

        // Act
        tower.Update(deltaTime: 0.1, enemies: [strong, weak]);

        // Assert: only the weak enemy was hit (5 - 4 = 1)
        Assert.Equal(1, weak.Health);
        Assert.Equal(10, strong.Health);
    }

    [Fact]
    public void ChangeTargeting_ToWeakest_ShootsWeakestEnemy()
    {
        // Arrange: tower starts with closest targeting, the strong enemy is closer
        var tower = CreateTower(damage: 4, targeting: new ClosestTargeting());
        var weak = CreateEnemyAt(x: 2, maxHealth: 5);
        var strong = CreateEnemyAt(x: 1, maxHealth: 10);

        // Act: the player switches to weakest during the game
        tower.ChangeTargeting(new WeakestTargeting());
        tower.Update(deltaTime: 0.1, enemies: [strong, weak]);

        // Assert: the weak enemy was hit, not the closest one (5 - 4 = 1)
        Assert.Equal(1, weak.Health);
        Assert.Equal(10, strong.Health);
    }

    // Builds a tower at (0, 0); tests pass the values that matter to them
    private static TowerModel CreateTower(
        double range = 3,
        int damage = 4,
        double fireRate = 1,
        ITargetingStrategy? targeting = null
    ) =>
        new(
            range: range,
            damage: damage,
            fireRate: fireRate,
            position: new(0, 0),
            targeting: targeting ?? new ClosestTargeting()
        );

    // Builds an enemy standing at (x, 0), its route heading toward (9, 0)
    private static EnemyModel CreateEnemyAt(double x, int maxHealth = 10) =>
        new(maxHealth: maxHealth, speed: 1, route: [new(x, 0), new(9, 0)]);
}
