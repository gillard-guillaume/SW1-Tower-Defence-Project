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

    [Fact]
    public void Type_Tile_ReturnsTileType()
    {
        // Act
        var viewModel = new TileViewModel(x: 0, y: 0, type: TileType.Path, tileSize: 32);

        // Assert
        Assert.Equal(TileType.Path, viewModel.Type);
    }

    [Fact]
    public void Size_Tile_IsTheTileSizeInPixels()
    {
        // Act
        var viewModel = new TileViewModel(x: 0, y: 0, type: TileType.Path, tileSize: 32);

        // Assert
        Assert.Equal(32, viewModel.Size);
    }
}
