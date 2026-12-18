using TowerDefence.Models.Tests.Helpers;
using TowerDefence.Models.Towers.AttackEffects;

namespace TowerDefence.Models.Tests.Towers.AttackEffects;

public class AreaEffectTests
{
    [Fact]
    public void Apply_EnemiesAroundTarget_AppliesWithinRadius()
    {
        // Arrange: damage 4 in a radius of 1 around the target at (2, 0)
        var effect = new AreaEffect(wrappedEffect: new DamageEffect(damage: 4), radius: 1);
        var target = SampleEnemies.At(x: 2, maxHealth: 10);
        var near = SampleEnemies.At(x: 2.5, maxHealth: 10);
        var far = SampleEnemies.At(x: 5, maxHealth: 10);

        // Act
        effect.Apply(target, enemies: [target, near, far]);

        // Assert: target and near enemy hit (10 - 4 = 6), far one out of the radius
        Assert.Equal(6, target.Health);
        Assert.Equal(6, near.Health);
        Assert.Equal(10, far.Health);
    }
}
