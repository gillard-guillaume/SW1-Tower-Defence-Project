namespace TowerDefence.Models.Enemies;

/// <summary>Stats of one kind of enemy, e.g. tank, used by EnemyFactory to create new enemies</summary>
/// <param name="Name">Name of this kind of enemy, e.g. "tank"</param>
/// <param name="Speed">Speed in tiles per second</param>
/// <param name="MaxHealth">Starting health</param>
/// <param name="Bounty">Gold earned when the enemy is killed</param>
/// <param name="DamageToBase">Damage dealt to the home base when the enemy reaches it</param>
/// <param name="IsFlying">Whether the enemy flies over the path</param>
public record EnemyStats(
    string Name,
    double Speed,
    int MaxHealth,
    int Bounty,
    int DamageToBase,
    bool IsFlying
);
