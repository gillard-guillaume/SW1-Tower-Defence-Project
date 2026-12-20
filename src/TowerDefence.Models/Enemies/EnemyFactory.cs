using TowerDefence.Models.Map;

namespace TowerDefence.Models.Enemies;

public class EnemyFactory : IEnemyFactory
{
    private readonly IReadOnlyDictionary<string, EnemyStats> _enemyStatsByName;
    private readonly MapModel _map;

    public EnemyFactory(IEnumerable<EnemyStats> enemyStats, MapModel map)
    {
        // Look up stats by name, ToDictionary throws if two kinds have the same name
        _enemyStatsByName = enemyStats.ToDictionary(stats => stats.Name);
        _map = map;
    }

    public EnemyModel Create(string enemy)
    {
        // An unknown kind gives a clear error instead of a KeyNotFoundException
        if (!_enemyStatsByName.TryGetValue(enemy, out EnemyStats? stats))
            throw new ArgumentException($"Unknown enemy kind '{enemy}'", nameof(enemy));

        return new(
            speed: stats.Speed,
            route: stats.IsFlying ? _map.FlyingRoute : _map.GroundRoute,
            isFlying: stats.IsFlying,
            maxHealth: stats.MaxHealth,
            bounty: stats.Bounty,
            damageToBase: stats.DamageToBase,
            damageResistance: stats.DamageResistance,
            slowResistance: stats.SlowResistance
        );
    }
}
