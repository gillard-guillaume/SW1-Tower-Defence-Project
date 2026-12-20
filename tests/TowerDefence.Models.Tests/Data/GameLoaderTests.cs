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
        var wavesJson = """
            [{ "name": "one-runner", "spawnGroups": [{ "enemy": "runner", "count": 1, "spawnInterval": 0, "startTime": 0 }] }]
            """;
        var levelsJson = """
            [{ "name": "Level 1", "map": "line", "startingGold": 50, "baseHealth": 20, "waves": ["one-runner"] }]
            """;

        // Act: load, then one tick so the wave spawns its enemy
        var (map, game) = GameLoader.Load(
            enemiesJson,
            mapsJson,
            wavesJson,
            levelsJson,
            "Level 1",
            "JasonBourne"
        );
        game.Update(0.1);
        ;

        // Assert
        Assert.Equal(new Position(3, 0), map.HomeBase);
        Assert.Equal(50, game.Player.Gold);
        Assert.Equal(20, game.HomeBase.Health);
        Assert.Single(game.Enemies);
    }

    [Fact]
    public void Load_RealDataFiles_GivesAPlayableGame()
    {
        // Arrange: the files of assets/data, copied next to the tests by the .csproj
        string folder = Path.Combine(AppContext.BaseDirectory, "GameData");

        // Act: load, then one tick so the first wave spawns its first enemy
        var (map, game) = GameLoader.Load(
            File.ReadAllText(Path.Combine(folder, "enemies.json")),
            File.ReadAllText(Path.Combine(folder, "maps.json")),
            File.ReadAllText(Path.Combine(folder, "waves.json")),
            File.ReadAllText(Path.Combine(folder, "levels.json")),
            "Level 1",
            "JasonBourne"
        );
        game.Update(0.1);

        // Assert
        Assert.NotEmpty(game.Enemies);
    }
}
