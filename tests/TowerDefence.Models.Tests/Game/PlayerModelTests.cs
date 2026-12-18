using TowerDefence.Models.Game;

namespace TowerDefence.Models.Tests.Game;

public class PlayerModelTests
{
    private const string PlayerName = "JasonBourne";

    [Fact]
    public void TrySpendGold_EnoughGold_ReturnsTrueAndRemovesGold()
    {
        // Arrange
        var player = new PlayerModel(userName: PlayerName, startingGold: 100);

        // Act: buy a tower costing 30
        bool spent = player.TrySpendGold(30);

        // Assert
        Assert.True(spent);
        Assert.Equal(70, player.Gold);
    }

    [Fact]
    public void TrySpendGold_NotEnoughGold_ReturnsFalseAndKeepsGold()
    {
        // Arrange
        var player = new PlayerModel(userName: PlayerName, startingGold: 20);

        // Act: try to buy a tower costing 30
        bool spent = player.TrySpendGold(30);

        // Assert: refused, gold unchanged
        Assert.False(spent);
        Assert.Equal(20, player.Gold);
    }

    [Fact]
    public void EarnGold_PositiveAmount_AddsGold()
    {
        // Arrange
        var player = new PlayerModel(userName: PlayerName, startingGold: 50);

        // Act: an enemy was killed
        player.EarnGold(10);

        // Assert
        Assert.Equal(60, player.Gold);
    }

    [Fact]
    public void EarnGold_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var player = new PlayerModel(userName: PlayerName, startingGold: 50);

        // Act + Assert: earning negative gold would secretly be a way to spend it
        Assert.Throws<ArgumentOutOfRangeException>(() => player.EarnGold(-10));
    }
}
