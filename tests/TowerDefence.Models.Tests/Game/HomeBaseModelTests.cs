using TowerDefence.Models.Game;

namespace TowerDefence.Models.Tests.Game;

public class HomeBaseModelTests
{
    [Fact]
    public void TakeDamage_PositiveAmount_ReducesHealth()
    {
        // Arrange
        var homeBase = new HomeBaseModel(maxHealth: 20);

        // Act: an enemy reached the base
        homeBase.TakeDamage(3);

        // Assert: 20 - 3 = 17
        Assert.Equal(17, homeBase.Health);
    }

    [Fact]
    public void TakeDamage_HealthReachesZero_IsDestroyed()
    {
        // Arrange
        var homeBase = new HomeBaseModel(maxHealth: 5);

        // Act: more damage than its health
        homeBase.TakeDamage(8);

        // Assert: health stops at 0, the base is destroyed
        Assert.Equal(0, homeBase.Health);
        Assert.True(homeBase.IsDestroyed);
    }
}
