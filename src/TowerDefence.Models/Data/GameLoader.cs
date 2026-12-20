using TowerDefence.Models.Enemies;
using TowerDefence.Models.Game;
using TowerDefence.Models.Map;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Data;

// Builds a game ready to play from the data files, so any launcher can reuse it
public static class GameLoader
{
    private const int BaseHealth = 20;
    private const int StartingGold = 100;

    public static (MapModel Map, GameModel Game) Load(
        string enemiesJson,
        string wavesJson,
        string mapText,
        string playerName
    )
    {
        MapModel map = MapLoader.Parse(mapText);
        var enemyFactory = new EnemyFactory(EnemyStatsLoader.Parse(enemiesJson), map);

        // One wave per entry of the waves file, all sharing the same factory
        List<Wave> waves = WaveLoader
            .Parse(wavesJson)
            .Select(settings => new Wave(settings.SpawnGroups, enemyFactory))
            .ToList();

        var game = new GameModel(
            waves,
            new HomeBaseModel(BaseHealth),
            new PlayerModel(playerName, StartingGold)
        );

        return (map, game);
    }
}
