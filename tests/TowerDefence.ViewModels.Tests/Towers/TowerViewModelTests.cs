using TowerDefence.ViewModels.Tests.Helpers;
using TowerDefence.ViewModels.Towers;

namespace TowerDefence.ViewModels.Tests.Towers;

public class TowerViewModelTests
{
    [Fact]
    public void Position_TowerOnTile_IsConvertedToPixels()
    {
        // Arrange: tower on tile (3, 2), tiles of 32 pixels
        var tower = SampleTowers.At(x: 3, y: 2);

        // Act
        var viewModel = new TowerViewModel(tower, tileSize: 32);

        // Assert
        Assert.Equal(96, viewModel.X);
        Assert.Equal(64, viewModel.Y);
    }
}