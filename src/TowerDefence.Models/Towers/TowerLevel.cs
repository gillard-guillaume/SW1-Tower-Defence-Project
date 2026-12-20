namespace TowerDefence.Models.Towers;

/// <summary>One level of a tower kind, as written in the towers file</summary>
/// <param name="Cost">Gold to build the tower (first level) or to upgrade to this level</param>
/// <param name="Range">Distance in tiles the tower can shoot at</param>
/// <param name="FireRate">Shots per second</param>
/// <param name="Effect">Name of what a shot does: "damage" or "slow"</param>
/// <param name="Damage">Health removed by a "damage" shot</param>
/// <param name="SlowFactor">Speed kept by a slowed enemy, e.g. 0.5 for half speed</param>
/// <param name="SlowDuration">Seconds an enemy stays slowed</param>
/// <param name="AreaRadius">Above 0, the shot hits every enemy this close to the target</param>
public record TowerLevel(
    int Cost,
    double Range,
    double FireRate,
    string Effect,
    int Damage = 0,
    double SlowFactor = 1,
    double SlowDuration = 0,
    double AreaRadius = 0
);
