using System.Text.Json;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Data;

public static class EnemyStatsLoader
{
    // JSON keys in camelCase (maxHealth) match the C# properties in PascalCase (MaxHealth)
    // A missing field throws an error instead of silently becoming 0
    private static readonly JsonSerializerOptions Options = new(JsonSerializerOptions.Web)
    {
        RespectRequiredConstructorParameters = true,
    };

    public static IReadOnlyList<EnemyStats> Parse(string json) =>
        JsonSerializer.Deserialize<List<EnemyStats>>(json, Options)
        ?? throw new FormatException("The enemy stats file is empty");
}
