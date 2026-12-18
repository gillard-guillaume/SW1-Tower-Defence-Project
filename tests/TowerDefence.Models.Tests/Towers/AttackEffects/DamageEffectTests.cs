using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers.AttackEffects;

namespace TowerDefence.Models.Tests.Towers.AttackEffects;

public class DamageEffectTests
{
    [Fact]
    public void Apply_EnemyNextToTarget_DamagesOnlyTarget()
    {
        // Arrange: a neighbour stands right next to the target, to check it is not hit
        var effect = new DamageEffect(damage: 4);
        var target = new EnemyModel(maxHealth: 10, speed: 1, route: [new(2, 0), new(9, 0)]);
        var neighbour = new EnemyModel(maxHealth: 10, speed: 1, route: [new(2.5, 0), new(9, 0)]);

        // Act
        effect.Apply(target, enemies: [target, neighbour]);

        // Assert: the target loses 4 health, the neighbour none (area needs an AreaEffect)
        Assert.Equal(6, target.Health);
        Assert.Equal(10, neighbour.Health);
    }
}
