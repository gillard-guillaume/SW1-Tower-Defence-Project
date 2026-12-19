using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;
using TowerDefence.Models.Tests.Helpers;

namespace TowerDefence.Models.Tests.Game;

public class GameModelTests
{
    [Fact]
    public void Update_MovesEnemies()
    {
        var enemy = new EnemyModel(
            speed: 1,
            route: [new Position(0, 0), new Position(10, 0)],
            isFlying: false,
            maxHealth: 10
        );
        var game = SampleGames.Create();
        game.AddEnemy(enemy);

        game.Update(2);

        Assert.Equal(8, enemy.RemainingDistance);
    }
}
