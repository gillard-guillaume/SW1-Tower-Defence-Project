using System.Text.Json;

namespace TowerDefence.Models.Data;

// Shared by every JSON loader, so all game data files follow the same rules
internal static class JsonOptions
{
    // JSON keys in camelCase (maxHealth) match the C# properties in PascalCase (MaxHealth)
    // A missing field throws an error instead of silently becoming 0
    public static readonly JsonSerializerOptions Strict = new(JsonSerializerOptions.Web)
    {
        RespectRequiredConstructorParameters = true,
    };
}
