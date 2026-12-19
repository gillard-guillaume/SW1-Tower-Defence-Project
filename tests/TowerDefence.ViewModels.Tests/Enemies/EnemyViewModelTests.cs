using TowerDefence.Models.Enemies;
using TowerDefence.ViewModels.Enemies;

namespace TowerDefence.ViewModels.Tests.Enemies;

public class EnemyViewModelTests
{
    [Fact]
    public void Position_EnemyOnTile_IsConvertedToPixels()
    {
        // Arrange: enemy on tile (3, 2), tiles of 32 pixels
        var enemy = new EnemyModel(
            speed: 1,
            route: [new(3, 2), new(9, 2)],
            isFlying: false,
            maxHealth: 10,
            bounty: 0,
            damageToBase: 1
        );

        // Act
        var viewModel = new EnemyViewModel(enemy, tileSize: 32);

        // Assert
        Assert.Equal(96, viewModel.X);
        Assert.Equal(64, viewModel.Y);
    }
}
