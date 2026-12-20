using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Game;

/// <summary>A level as written in the levels file</summary>
/// <param name="Name">Name of the level, e.g. "Level 1"</param>
/// <param name="Map">Name of the map the level is played on</param>
/// <param name="StartingGold">Gold the player starts with</param>
/// <param name="BaseHealth">Health of the home base</param>
/// <param name="Waves">The waves of the level, in order</param>
public record LevelSettings(
    string Name,
    string Map,
    int StartingGold,
    int BaseHealth,
    IReadOnlyList<WaveSettings> Waves
);
