using System.Text.Json;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Data;

public static class WaveLoader
{
    // Turns the JSON text into the settings of each wave
    public static IReadOnlyList<WaveSettings> Parse(string json) =>
        JsonSerializer.Deserialize<List<WaveSettings>>(json, JsonOptions.Strict)
        ?? throw new FormatException("The waves file is empty");
}
