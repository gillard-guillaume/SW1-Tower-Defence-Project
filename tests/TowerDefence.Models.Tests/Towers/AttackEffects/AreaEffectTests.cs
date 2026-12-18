using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers.AttackEffects;

namespace TowerDefence.Models.Tests.Towers.AttackEffects;

public class AreaEffectTests
{
    [Fact]
    public void Apply_EnemiesAroundTarget_AppliesWithinRadius()
    {
        // Arrange: damage 4 in a radius of 1 around the target at (2, 0)
        var effect = new AreaEffect(wrappedEffect: new DamageEffect(damage: 4), radius: 1);
        var target = CreateEnemyAt(x: 2, maxHealth: 10);
        var near = CreateEnemyAt(x: 2.5, maxHealth: 10);
        var far = CreateEnemyAt(x: 5, maxHealth: 10);

        // Act
        effect.Apply(target, enemies: [target, near, far]);

        // Assert: target and near enemy hit (10 - 4 = 6), far one out of the radius
        Assert.Equal(6, target.Health);
        Assert.Equal(6, near.Health);
        Assert.Equal(10, far.Health);
    }

    // Builds an enemy standing at (x, 0), its route heading toward (9, 0)
    private static EnemyModel CreateEnemyAt(double x = 0, int maxHealth = 10, double speed = 1) =>
        new(maxHealth: maxHealth, speed: speed, route: [new(x, 0), new(9, 0)]);
}
