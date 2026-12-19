using TowerDefence.Models.Data;
using TowerDefence.Models.Map;
using TowerDefence.ViewModels.Game;
using TowerDefence.ViewModels.Tests.Helpers;

namespace TowerDefence.ViewModels.Tests.Game;

public class GameViewModelTests
{
    [Fact]
    public void Tiles_FourByThreeMap_HasOneTilePerSquare()
    {
        // Arrange: 4 columns, 3 rows, base in the bottom right corner
        var map = MapLoader.Parse(
            """
            S#..
            .#..
            .##B
            """
        );

        // Act
        var viewModel = new GameViewModel(SampleGames.Create(), map, tileSize: 32);

        // Assert: 12 tiles, and the base tile is at its place in pixels
        Assert.Equal(12, viewModel.Tiles.Count);
        Assert.Contains(
            viewModel.Tiles,
            tile => (tile.X == 96) && (tile.Y == 64) && (tile.Type == TileType.HomeBase)
        );
    }
}