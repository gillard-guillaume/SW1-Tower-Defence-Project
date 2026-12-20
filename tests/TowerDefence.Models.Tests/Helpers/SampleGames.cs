using TowerDefence.Models.Data;
using TowerDefence.Models.Game;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Tests.Helpers;

public static class SampleGames
{
    private const string UserName = "JasonBourne";

    private const string SampleMap = """
        S##B
        ....
        """;

    public static GameModel Create(
        int baseHealth = 100,
        int startingGold = 0,
        IReadOnlyList<Wave>? waves = null
    ) =>
        new(
            MapLoader.Parse(SampleMap),
            waves ?? [],
            new HomeBaseModel(baseHealth),
            new PlayerModel(UserName, startingGold)
        );
}
