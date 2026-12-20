using TowerDefence.Models.Data;
using TowerDefence.Models.Game;

namespace TowerDefence.ViewModels.Tests.Helpers;

public static class SampleGames
{
    private const string UserName = "JasonBourne";

    // Builds a game without waves, a healthy base and no gold
    public static GameModel Create(int baseHealth = 100, int startingGold = 0) =>
        new(
            MapLoader.Parse("S##B"),
            [],
            new HomeBaseModel(baseHealth),
            new PlayerModel(UserName, startingGold)
        );
}
