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
        EnemyStats stats = _enemyStatsByName[enemy];
        return new(
            speed: stats.Speed,
            route: stats.IsFlying ? _map.FlyingRoute : _map.GroundRoute,
            isFlying: stats.IsFlying,
            maxHealth: stats.MaxHealth,
            bounty: stats.Bounty,
            damageToBase: stats.DamageToBase
        );
    }
}
