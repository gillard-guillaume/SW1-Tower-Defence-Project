using System.Text.Json;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Game;
using TowerDefence.Models.Map;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Data;

// Builds a game ready to play from the text of the data files, so any launcher can reuse it
public static class GameLoader
{
    // JSON keys in camelCase (maxHealth) match the C# properties in PascalCase (MaxHealth)
    // A missing field throws an error instead of silently becoming 0
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerOptions.Web)
    {
        RespectRequiredConstructorParameters = true,
    };

    public static (MapModel Map, GameModel Game, IReadOnlyList<TowerStats> Towers) Load(
        string enemiesJson,
        string mapsJson,
        string wavesJson,
        string levelsJson,
        string towersJson,
        string levelName,
        string playerName
    )
    {
        // Single throws if the name is missing or used twice
        LevelSettings levelSettings = Parse<LevelSettings>(levelsJson)
            .Single(candidate => candidate.Name == levelName);

        MapSettings mapSettings = Parse<MapSettings>(mapsJson)
            .Single(candidate => candidate.Name == levelSettings.Map);

        MapModel map = MapLoader.Parse(string.Join('\n', mapSettings.Tiles));

        var enemyFactory = new EnemyFactory(Parse<EnemyStats>(enemiesJson), map);

        List<WaveSettings> allWaves = Parse<WaveSettings>(wavesJson);

        // A new Wave per name, each one keeps track of its own progress
        List<Wave> waves = levelSettings
            .Waves.Select(name => allWaves.Single(candidate => candidate.Name == name))
            .Select(settings => new Wave(settings.SpawnGroups, enemyFactory))
            .ToList();

        var game = new GameModel(
            map,
            waves,
            new HomeBaseModel(levelSettings.BaseHealth),
            new PlayerModel(playerName, levelSettings.StartingGold)
        );

        return (map, game, Parse<TowerStats>(towersJson));
    }

    // Generic method: T is chosen by the caller, Parse<LevelSettings> reads a list of levels
    private static List<T> Parse<T>(string json) =>
        JsonSerializer.Deserialize<List<T>>(json, JsonOptions)
        ?? throw new FormatException("The data file is empty");
}
