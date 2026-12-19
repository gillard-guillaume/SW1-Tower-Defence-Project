using TowerDefence.Models.Data;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Tests.Data;

public class MapLoaderTests
{
    [Fact]
    public void Parse_EachLetter_GivesMatchingTile()
    {
        // Arrange: a valid map with one letter of each kind
        var text = """
            S#B
            .#.
            """;

        // Act
        var map = MapLoader.Parse(text);

        // Assert: x is the column, y the row
        Assert.Equal(TileType.Spawn, map.GetTileAt(x: 0, y: 0));
        Assert.Equal(TileType.Path, map.GetTileAt(x: 1, y: 0));
        Assert.Equal(TileType.HomeBase, map.GetTileAt(x: 2, y: 0));
        Assert.Equal(TileType.Buildable, map.GetTileAt(x: 0, y: 1));
    }

    [Fact]
    public void Parse_UnknownLetter_ThrowsFormatException()
    {
        // Arrange: X is not a map letter
        var text = "S#X#B";

        // Act + Assert
        Assert.Throws<FormatException>(() => MapLoader.Parse(text));
    }

    [Fact]
    public void Parse_RowsOfDifferentLengths_ThrowsFormatException()
    {
        // Arrange: the second row is shorter
        var text = """
            S#B
            .#
            """;

        // Act + Assert
        Assert.Throws<FormatException>(() => MapLoader.Parse(text));
    }
}
