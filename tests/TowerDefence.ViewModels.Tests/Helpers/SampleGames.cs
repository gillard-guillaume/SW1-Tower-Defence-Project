using TowerDefence.Models.Data;
using TowerDefence.Models.Game;

namespace TowerDefence.ViewModels.Tests.Helpers;

public static class SampleGames
{
    private const string UserName = "JasonBourne";

    // Path on the first row, buildable tiles on the second
    private const string SampleMap = """
        S##B
        ....
        """;

    public static GameModel Create(int baseHealth = 100, int startingGold = 0) =>
        new(
            MapLoader.Parse(SampleMap),
            [],
            new HomeBaseModel(baseHealth),
            new PlayerModel(UserName, startingGold)
        );
}
