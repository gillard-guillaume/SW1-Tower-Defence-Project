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
        Assert.Equal(new Position(3, 0), map.HomeBase);
    }

    [Fact]
    public void GroundRoute_PathWithCorners_FollowsItFromSpawnToBase()
    {
        // Arrange + Act: the path goes right, down twice, then right to the base
        var map = MapLoader.Parse(
            """
            S#..
            .#..
            .##B
            """
        );

        // Assert: every tile of the path, in walking order
        Assert.Equal(
            [new(0, 0), new(1, 0), new(1, 1), new(1, 2), new(2, 2), new(3, 2)],
            map.GroundRoute
        );
    }

    [Fact]
    public void FlyingRoute_AnyPath_GoesStraightFromSpawnToHomeBase()
    {
        // Arrange + Act: a winding path that flyers ignore
        var map = MapLoader.Parse(
            """
            S#..
            .#..
            .##B
            """
        );

        // Assert
        Assert.Equal([new(0, 0), new(3, 2)], map.FlyingRoute);
    }

    [Fact]
    public void Size_ThreeRowsOfFourTiles_IsFourWideAndThreeHigh()
    {
        // Arrange + Act
        var map = MapLoader.Parse(
            """
            S#..
            .#..
            .##B
            """
        );

        // Assert
        Assert.Equal(4, map.Width);
        Assert.Equal(3, map.Height);
    }
}
