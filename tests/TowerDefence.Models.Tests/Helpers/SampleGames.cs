using TowerDefence.Models.Game;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models.Tests.Helpers;

public static class SampleGames
{
    private const string UserName = "JasonBourne";

    public static GameModel Create(
        int baseHealth = 100,
        int startingGold = 0,
        IReadOnlyList<Wave>? waves = null
    ) => new(waves ?? [], new HomeBaseModel(baseHealth), new PlayerModel(UserName, startingGold));
}
