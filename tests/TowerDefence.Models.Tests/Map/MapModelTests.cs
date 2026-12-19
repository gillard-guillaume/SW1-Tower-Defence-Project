using TowerDefence.Models.Data;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Tests.Map;

public class MapModelTests
{
    [Fact]
    public void Constructor_OneSpawnAndOneBase_FindsTheirPositions()
    {
        // Arrange + Act: spawn on the left, base on the right
        var map = MapLoader.Parse("S##B");

        // Assert
        Assert.Equal(new Position(0, 0), map.Spawn);
        Assert.Equal(new Position(3, 0), map.Base);
    }
}
