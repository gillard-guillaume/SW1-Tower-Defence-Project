using TowerDefence.Models.Towers;

namespace TowerDefence.Models.Tests.Helpers;

public static class SampleTowerStats
{
    public static TowerStats Create(int cost = 50) =>
        new(
            Name: "archer",
            CanTargetFlying: true,
            Levels: [new TowerLevel(Cost: cost, Range: 3, FireRate: 1, Effect: "damage", Damage: 4)]
        );
}
