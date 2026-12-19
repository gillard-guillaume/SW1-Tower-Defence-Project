using TowerDefence.Models.Game;

namespace TowerDefence.Models.Tests.Helpers;

public static class SampleGames
{
    private const string UserName = "JasonBourne";

    public static GameModel Create(int baseHealth = 100, int startingGold = 0) =>
        new(new HomeBaseModel(baseHealth), new PlayerModel(UserName, startingGold));
}
