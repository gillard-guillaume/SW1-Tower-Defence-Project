using System.Text.Json;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Data;

public static class EnemyStatsLoader
{
    // Turns the JSON text into a list of EnemyStats, one per { } object in the file
    public static IReadOnlyList<EnemyStats> Parse(string json) =>
        JsonSerializer.Deserialize<List<EnemyStats>>(json, JsonOptions.Strict)
        ?? throw new FormatException("The enemy stats file is empty");
}
