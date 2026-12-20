using TowerDefence.Models.Towers;

namespace TowerDefence.ViewModels.Tests.Helpers;

public static class SampleTowerStats
{
    public static TowerStats Create(string name = "archer", int cost = 50, int upgradeCost = 30) =>
        new(
            Name: name,
            CanTargetFlyingEnemies: true,
            AttackEffect: "damage",
            Levels:
            [
                new TowerLevel(Cost: cost, Range: 3, FireRate: 1, Damage: 4),
                new TowerLevel(Cost: upgradeCost, Range: 4, FireRate: 2, Damage: 6),
            ]
        );
}
