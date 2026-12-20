using TowerDefence.Models.Data;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Tests.Data;

public class GameLoaderTests
{
    [Fact]
    public void Load_OneWaveOfOneRunner_GameSpawnsTheRunner()
    {
        // Arrange: one kind of enemy, one wave of one runner, a straight path
        var enemiesJson = """
            [{ "name": "runner", "speed": 2, "maxHealth": 5, "bounty": 3, "damageToBase": 1, "isFlying": false }]
            """;
        var wavesJson = """
            [{ "spawnGroups": [{ "enemy": "runner", "count": 1, "spawnInterval": 0, "startTime": 0 }] }]
            """;

        // Act: load, then one tick so the wave spawns its enemy
        var (map, game) = GameLoader.Load(enemiesJson, wavesJson, "S##B", "JasonBourne");
        game.Update(0.1);

        // Assert
        Assert.Equal(new Position(3, 0), map.HomeBase);
        Assert.Single(game.Enemies);
    }
}
