using System.Text.Json;
using TowerDefence.Models.Data;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Tests.Data;

public class EnemyStatsLoaderTests
{
    [Fact]
    public void Parse_ValidJson_GivesEnemyStats()
    {
        // Arrange: the same format as assets/data/enemies.json
        var json = """
            [{ "name": "tank", "speed": 0.5, "maxHealth": 30, "bounty": 10, "damageToBase": 5, "isFlying": false }]
            """;

        // Act
        var stats = EnemyStatsLoader.Parse(json);

        // Assert: records with the same values are equal
        Assert.Equal(
            [
                new EnemyStats(
                    Name: "tank",
                    Speed: 0.5,
                    MaxHealth: 30,
                    Bounty: 10,
                    DamageToBase: 5,
                    IsFlying: false
                ),
            ],
            stats
        );
    }

    [Fact]
    public void Parse_MissingField_ThrowsJsonException()
    {
        // Arrange: no speed
        var json = """
            [{ "name": "tank", "maxHealth": 30, "bounty": 10, "damageToBase": 5, "isFlying": false }]
            """;

        // Act + Assert
        Assert.Throws<JsonException>(() => EnemyStatsLoader.Parse(json));
    }
}
