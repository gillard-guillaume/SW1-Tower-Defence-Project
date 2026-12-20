using System.Text.Json;
using TowerDefence.Models.Data;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Tests.Data;

public class GameLoaderTests
{
    [Fact]
    public void Load_LevelWithOneRunner_BuildsItsMapAndGame()
    {
        // Arrange: one kind of enemy, one map, one wave, one level using them, one kind of tower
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
        var towersJson = """
            [{ "name": "archer", "canTargetFlyingEnemies": true, "attackEffect": "damage",
               "levels": [{ "cost": 50, "range": 3, "fireRate": 1, "damage": 4 }] }]
            """;

        // Act: load, then one tick so the wave spawns its enemy
        var (map, game, towers) = GameLoader.Load(
            enemiesJson,
            mapsJson,
            wavesJson,
            levelsJson,
            towersJson,
            "Level 1",
            "JasonBourne"
        );
        game.Update(0.1);

        // Assert
        Assert.Equal(new Position(3, 0), map.HomeBase);
        Assert.Equal(50, game.Player.Gold);
        Assert.Equal(20, game.HomeBase.Health);
        Assert.Single(game.Enemies);
        Assert.Equal("archer", Assert.Single(towers).Name);
    }

    [Fact]
    public void Load_RealDataFiles_GivesAPlayableGame()
    {
        // Arrange: the files of assets/data, copied next to the tests by the .csproj
        string folder = Path.Combine(AppContext.BaseDirectory, "GameData");

        // Act: load, then one tick so the first wave spawns its first enemy
        var (map, game, towers) = GameLoader.Load(
            File.ReadAllText(Path.Combine(folder, "enemies.json")),
            File.ReadAllText(Path.Combine(folder, "maps.json")),
            File.ReadAllText(Path.Combine(folder, "waves.json")),
            File.ReadAllText(Path.Combine(folder, "levels.json")),
            File.ReadAllText(Path.Combine(folder, "towers.json")),
            "Level 1",
            "JasonBourne"
        );
        game.Update(0.1);

        // Assert
        Assert.NotEmpty(game.Enemies);
        Assert.Equal(3, towers.Count);
    }

    [Fact]
    public void Load_EnemyWithMissingField_ThrowsJsonException()
    {
        // Arrange: the runner has no speed
        var enemiesJson = """
            [{ "name": "runner", "maxHealth": 5, "bounty": 3, "damageToBase": 1, "isFlying": false }]
            """;
        var mapsJson = """[{ "name": "line", "tiles": ["S##B"] }]""";
        var wavesJson = "[]";
        var levelsJson = """
            [{ "name": "Level 1", "map": "line", "startingGold": 50, "baseHealth": 20, "waves": [] }]
            """;
        var towersJson = "[]";

        // Act + Assert
        Assert.Throws<JsonException>(() =>
            GameLoader.Load(
                enemiesJson,
                mapsJson,
                wavesJson,
                levelsJson,
                towersJson,
                "Level 1",
                "JasonBourne"
            )
        );
    }
}
