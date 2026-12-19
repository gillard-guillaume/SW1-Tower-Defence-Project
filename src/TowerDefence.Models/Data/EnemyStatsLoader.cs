using System.Text.Json;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Data;

public static class EnemyStatsLoader
{
    public static IReadOnlyList<EnemyStats> Parse(string json) =>
        // JSON keys in camelCase (maxHealth) match the C# properties in PascalCase (MaxHealth)
        JsonSerializer.Deserialize<List<EnemyStats>>(json, JsonSerializerOptions.Web)
        ?? throw new FormatException("The enemy stats file is empty");
}
