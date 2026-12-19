using TowerDefence.Models.Game;

namespace TowerDefence.ViewModels.Tests.Helpers;

public static class SampleGames
{
    private const string UserName = "JasonBourne";

    // Builds a game without waves, a healthy base and no gold
    public static GameModel Create() =>
        new([], new HomeBaseModel(100), new PlayerModel(UserName, 0));
}
