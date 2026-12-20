using System.Text.Json;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Game;
using TowerDefence.Models.Map;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Data;

// Builds a game ready to play from the text of the data files, so any launcher can reuse it
public static class GameLoader
{
    public static (MapModel Map, GameModel Game) Load(
        string enemiesJson,
        string mapsJson,
        string levelsJson,
        string levelName,
        string playerName
    )
    {
        // Single throws if the name is missing or used twice
        LevelSettings level = Parse<LevelSettings>(levelsJson)
            .Single(candidate => candidate.Name == levelName);
        MapSettings mapSettings = Parse<MapSettings>(mapsJson)
            .Single(candidate => candidate.Name == level.Map);

        MapModel map = MapLoader.Parse(string.Join('\n', mapSettings.Tiles));
        var enemyFactory = new EnemyFactory(EnemyStatsLoader.Parse(enemiesJson), map);

        // One wave per entry of the level, all sharing the same factory
        List<Wave> waves = level
            .Waves.Select(settings => new Wave(settings.SpawnGroups, enemyFactory))
            .ToList();

        var game = new GameModel(
            waves,
            new HomeBaseModel(level.BaseHealth),
            new PlayerModel(playerName, level.StartingGold)
        );

        return (map, game);
    }

    // Generic method: T is chosen by the caller, Parse<LevelSettings> reads a list of levels
    private static List<T> Parse<T>(string json) =>
        JsonSerializer.Deserialize<List<T>>(json, JsonOptions.Strict)
        ?? throw new FormatException("The data file is empty");
}
