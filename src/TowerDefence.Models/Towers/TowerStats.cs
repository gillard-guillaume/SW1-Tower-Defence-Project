namespace TowerDefence.Models.Towers;

/// <summary>Stats of one kind of tower, e.g. archer, as written in the towers file</summary>
/// <param name="Name">Name of this kind of tower, e.g. "archer"</param>
/// <param name="CanTargetFlyingEnemies">Whether the tower can shoot flying enemies</param>
/// <param name="AttackEffect">Name of what a shot does: "damage" or "slow"</param>
/// <param name="Levels">The levels of the tower, the first one is the built tower</param>
public record TowerStats(
    string Name,
    bool CanTargetFlyingEnemies,
    string AttackEffect,
    IReadOnlyList<TowerLevel> Levels
)
{
    /// <summary>Gold to build the tower: the cost of its first level</summary>
    public int BuildCost => Levels[0].Cost;
}
