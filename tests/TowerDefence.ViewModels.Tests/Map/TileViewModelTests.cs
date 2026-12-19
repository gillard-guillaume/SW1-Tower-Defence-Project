using TowerDefence.Models.Map;
using TowerDefence.ViewModels.Map;

namespace TowerDefence.ViewModels.Tests.Map;

public class TileViewModelTests
{
    [Fact]
    public void Position_Tile_IsConvertedToPixels()
    {
        // Act: tile (3, 2), tiles of 32 pixels
        var viewModel = new TileViewModel(x: 3, y: 2, type: TileType.Path, tileSize: 32);

        // Assert
        Assert.Equal(96, viewModel.X);
        Assert.Equal(64, viewModel.Y);
    }
}