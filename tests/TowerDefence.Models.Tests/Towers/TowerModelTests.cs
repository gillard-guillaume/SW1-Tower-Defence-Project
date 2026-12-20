using TowerDefence.Models.Tests.Helpers;
using TowerDefence.Models.Towers.AttackEffects;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Tests.Towers;

public class TowerModelTests
{
    [Fact]
    public void Update_EnemyInRange_DamagesIt()
    {
        // Arrange: tower at (0, 0) with range 3, enemy 2 tiles away
        var tower = SampleTowers.AtOrigin(range: 3, attackEffect: new DamageEffect(damage: 4));
        var enemy = SampleEnemies.At(x: 2, maxHealth: 10);

        // Act
        tower.Update(deltaTime: 0.1, enemies: [enemy]);

        // Assert: 10 - 4 = 6
        Assert.Equal(6, enemy.Health);
    }

    [Fact]
    public void Update_EnemyOutOfRange_DoesNotDamageIt()
    {
        // Arrange: tower at (0, 0) with range 3, enemy 5 tiles away
        var tower = SampleTowers.AtOrigin(range: 3);
        var enemy = SampleEnemies.At(x: 5, maxHealth: 10);

        // Act
        tower.Update(deltaTime: 0.1, enemies: [enemy]);

        // Assert: health unchanged
        Assert.Equal(10, enemy.Health);
    }

    [Fact]
    public void Update_SecondTickBeforeReload_DoesNotShoot()
    {
        // Arrange: 1 shot per second, enemy in range
        var tower = SampleTowers.AtOrigin(fireRate: 1, attackEffect: new DamageEffect(damage: 4));
        var enemy = SampleEnemies.At(x: 2, maxHealth: 10);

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
        var tower = SampleTowers.AtOrigin(
            targetingStrategy: new WeakestTargeting(),
            attackEffect: new DamageEffect(damage: 4)
        );
        var weak = SampleEnemies.At(x: 2, maxHealth: 5);
        var strong = SampleEnemies.At(x: 1, maxHealth: 10);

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
        var tower = SampleTowers.AtOrigin(
            targetingStrategy: new ClosestTargeting(),
            attackEffect: new DamageEffect(damage: 4)
        );
        var weak = SampleEnemies.At(x: 2, maxHealth: 5);
        var strong = SampleEnemies.At(x: 1, maxHealth: 10);

        // Act: the player switches to weakest during the game
        tower.ChangeTargeting(new WeakestTargeting());
        tower.Update(deltaTime: 0.1, enemies: [strong, weak]);

        // Assert: the weak enemy was hit, not the closest one (5 - 4 = 1)
        Assert.Equal(1, weak.Health);
        Assert.Equal(10, strong.Health);
    }

    [Fact]
    public void Update_AreaEffect_HitsEnemiesNearTarget()
    {
        // Arrange: area damage 4 in a radius of 1, two enemies close together
        var tower = SampleTowers.AtOrigin(
            attackEffect: new AreaEffect(wrappedEffect: new DamageEffect(damage: 4), radius: 1)
        );
        var target = SampleEnemies.At(x: 2, maxHealth: 10);
        var neighbour = SampleEnemies.At(x: 2.5, maxHealth: 10);

        // Act
        tower.Update(deltaTime: 0.1, enemies: [target, neighbour]);

        // Assert: both lose 4 health
        Assert.Equal(6, target.Health);
        Assert.Equal(6, neighbour.Health);
    }

    [Fact]
    public void Update_GroundOnlyTower_IgnoresFlyingEnemy()
    {
        // Arrange: a tower that cannot target flying enemies, a flyer in range
        var tower = SampleTowers.AtOrigin(
            canTargetFlyingEnemies: false,
            attackEffect: new DamageEffect(damage: 4)
        );
        var flyer = SampleEnemies.At(x: 2, maxHealth: 10, isFlying: true);

        // Act
        tower.Update(deltaTime: 0.1, enemies: [flyer]);

        // Assert: health unchanged
        Assert.Equal(10, flyer.Health);
    }

    [Fact]
    public void Update_DeadEnemyInRange_ShootsLivingOne()
    {
        // Arrange: weakest targeting would pick the dead enemy (0 health) if it were not filtered out
        var tower = SampleTowers.AtOrigin(
            targetingStrategy: new WeakestTargeting(),
            attackEffect: new DamageEffect(damage: 4)
        );
        var dead = SampleEnemies.At(x: 1, maxHealth: 5);
        dead.TakeDamage(5);
        var alive = SampleEnemies.At(x: 2, maxHealth: 10);

        // Act
        tower.Update(deltaTime: 0.1, enemies: [dead, alive]);

        // Assert: the living enemy was hit (10 - 4 = 6)
        Assert.Equal(6, alive.Health);
    }

    [Fact]
    public void Constructor_ZeroFireRate_ThrowsArgumentOutOfRangeException()
    {
        // Act + Assert: a fire rate of 0 would make a tower that never reloads
        Assert.Throws<ArgumentOutOfRangeException>(() => SampleTowers.AtOrigin(fireRate: 0));
    }
}
