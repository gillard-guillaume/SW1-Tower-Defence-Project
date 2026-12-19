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

    [Fact]
    public void Refresh_EnemyMoved_NotifiesPositionChanged()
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
        var viewModel = new EnemyViewModel(enemy, tileSize: 32);
        var changedProperties = new List<string?>();
        viewModel.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);
        enemy.Move(1);

        // Act
        viewModel.Refresh();

        // Assert
        Assert.Contains(nameof(EnemyViewModel.X), changedProperties);
        Assert.Contains(nameof(EnemyViewModel.Y), changedProperties);
    }

    [Fact]
    public void Health_EnemyDamaged_ReturnsEnemyHealth()
    {
        // Arrange
        var enemy = new EnemyModel(
            speed: 1,
            route: [new(3, 2), new(9, 2)],
            isFlying: false,
            maxHealth: 10,
            bounty: 0,
            damageToBase: 1
        );
        var viewModel = new EnemyViewModel(enemy, tileSize: 32);

        // Act
        enemy.TakeDamage(3);

        // Assert
        Assert.Equal(7, viewModel.Health);
    }

    [Fact]
    public void Refresh_EnemyDamaged_NotifiesHealthChanged()
    {
        // Arrange
        var enemy = new EnemyModel(
            speed: 1,
            route: [new(3, 2), new(9, 2)],
            isFlying: false,
            maxHealth: 10,
            bounty: 0,
            damageToBase: 1
        );
        var viewModel = new EnemyViewModel(enemy, tileSize: 32);
        var changedProperties = new List<string?>();
        viewModel.PropertyChanged += (_, e) => changedProperties.Add(e.PropertyName);
        enemy.TakeDamage(3);

        // Act
        viewModel.Refresh();

        // Assert
        Assert.Contains(nameof(EnemyViewModel.Health), changedProperties);
    }
}
