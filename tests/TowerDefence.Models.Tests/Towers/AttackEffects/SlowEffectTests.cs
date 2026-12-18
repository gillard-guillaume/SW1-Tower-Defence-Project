using TowerDefence.Models.Map;
using TowerDefence.Models.Tests.Helpers;
using TowerDefence.Models.Towers.AttackEffects;

namespace TowerDefence.Models.Tests.Towers.AttackEffects;

public class SlowEffectTests
{
    [Fact]
    public void Apply_Target_MovesAtReducedSpeed()
    {
        // Arrange: enemy at speed 2, effect halves its speed for 5 seconds
        var effect = new SlowEffect(speedFactor: 0.5, duration: 5);
        var target = SampleEnemies.OnRoute(route: [new(0, 0), new(9, 0)], speed: 2);

        // Act
        effect.Apply(target, enemies: [target]);
        target.Move(deltaTime: 1);

        // Assert: 2 tiles/s × 0.5 × 1 s = 1 tile
        Assert.Equal(new Position(1, 0), target.Position);
    }
}
