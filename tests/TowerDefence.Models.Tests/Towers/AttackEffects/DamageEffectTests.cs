using TowerDefence.Models.Tests.Helpers;
using TowerDefence.Models.Towers.AttackEffects;

namespace TowerDefence.Models.Tests.Towers.AttackEffects;

public class DamageEffectTests
{
    [Fact]
    public void Apply_EnemyNextToTarget_DamagesOnlyTarget()
    {
        // Arrange: a neighbour stands right next to the target, to check it is not hit
        var effect = new DamageEffect(damage: 4);
        var target = SampleEnemies.At(x: 2, maxHealth: 10);
        var neighbour = SampleEnemies.At(x: 2.5, maxHealth: 10);

        // Act
        effect.Apply(target, enemies: [target, neighbour]);

        // Assert: the target loses 4 health, the neighbour none (area needs an AreaEffect)
        Assert.Equal(6, target.Health);
        Assert.Equal(10, neighbour.Health);
    }
}
