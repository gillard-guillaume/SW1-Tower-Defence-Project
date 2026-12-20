namespace TowerDefence.Models.Towers;

/// <summary>Stats of one kind of tower, e.g. cannon, as written in the towers file</summary>
/// <param name="Name">Name of this kind of tower, e.g. "cannon"</param>
/// <param name="CanTargetFlying">Whether the tower can shoot flying enemies</param>
/// <param name="Levels">The levels of the tower, the first one is the built tower</param>
public record TowerStats(string Name, bool CanTargetFlying, IReadOnlyList<TowerLevel> Levels);
