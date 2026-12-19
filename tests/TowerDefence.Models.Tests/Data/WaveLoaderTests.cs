using System.Text.Json;
using TowerDefence.Models.Data;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Tests.Data;

public class WaveLoaderTests
{
    [Fact]
    public void Parse_ValidJson_GivesTheSettingsOfEachWave()
    {
        // Arrange: the same format as assets/data/waves.json, two waves of one group each
        var json = """
            [
              { "spawnGroups": [{ "enemy": "runner", "count": 5, "spawnInterval": 1, "startTime": 0 }] },
              { "spawnGroups": [{ "enemy": "tank", "count": 1, "spawnInterval": 0, "startTime": 3 }] }
            ]
            """;

        // Act
        var waves = WaveLoader.Parse(json);

        // Assert: compare the groups, a record holding a list compares the list object, not its content
        Assert.Equal(2, waves.Count);
        Assert.Equal(
            [new SpawnGroup(Enemy: "runner", Count: 5, SpawnInterval: 1, StartTime: 0)],
            waves[0].SpawnGroups
        );
        Assert.Equal(
            [new SpawnGroup(Enemy: "tank", Count: 1, SpawnInterval: 0, StartTime: 3)],
            waves[1].SpawnGroups
        );
    }

    [Fact]
    public void Parse_MissingField_ThrowsJsonException()
    {
        // Arrange: no startTime
        var json = """
            [{ "spawnGroups": [{ "enemy": "runner", "count": 5, "spawnInterval": 1 }] }]
            """;

        // Act + Assert
        Assert.Throws<JsonException>(() => WaveLoader.Parse(json));
    }
}
