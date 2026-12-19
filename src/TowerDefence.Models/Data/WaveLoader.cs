using System.Text.Json;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Data;

public static class WaveLoader
{
    // Turns the JSON text into the waves, each wave being a list of spawn groups
    public static IReadOnlyList<IReadOnlyList<SpawnGroup>> Parse(string json) =>
        JsonSerializer.Deserialize<List<List<SpawnGroup>>>(json, JsonOptions.Strict)
        ?? throw new FormatException("The waves file is empty");
}
