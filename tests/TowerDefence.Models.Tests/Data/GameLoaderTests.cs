using TowerDefence.Models.Data;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Tests.Data;

public class GameLoaderTests
{
    [Fact]
    public void Load_LevelWithOneRunner_BuildsItsMapAndGame()
    {
        // Arrange: one kind of enemy, one map, one level using it
        var enemiesJson = """
            [{ "name": "runner", "speed": 2, "maxHealth": 5, "bounty": 3, "damageToBase": 1, "isFlying": false }]
            """;
        var mapsJson = """
            [{ "name": "line", "tiles": ["S##B"] }]
            """;
        var levelsJson = """
            [{
              "name": "Level 1", "map": "line", "startingGold": 50, "baseHealth": 20,
              "waves": [{ "spawnGroups": [{ "enemy": "runner", "count": 1, "spawnInterval": 0, "startTime": 0 }] }]
            }]
            """;

        // Act: load, then one tick so the wave spawns its enemy
        var (map, game) = GameLoader.Load(
            enemiesJson,
            mapsJson,
            levelsJson,
            "Level 1",
            "JasonBourne"
        );
        game.Update(0.1);

        // Assert
        Assert.Equal(new Position(3, 0), map.HomeBase);
        Assert.Equal(50, game.Player.Gold);
        Assert.Equal(20, game.HomeBase.Health);
        Assert.Single(game.Enemies);
    }
}
