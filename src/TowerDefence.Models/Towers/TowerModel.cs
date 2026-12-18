using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Towers;

public class TowerModel
{
    private readonly double _range;
    private readonly int _damage;

    public TowerModel(Position position, double range, int damage)
    {
        _range = range;
        _damage = damage;
        Position = position;
    }

    public Position Position { get; }

    // Recomputes the enemies in range every tick instead of keeping a list per tower:
    // nothing to keep in sync when enemies die, leave range or reach the base
    public void Update(IReadOnlyList<EnemyModel> enemies)
    {
        foreach (EnemyModel enemy in enemies)
        {
            if (Position.DistanceTo(enemy.Position) <= _range)
            {
                enemy.TakeDamage(_damage);
                return; // one shot per update for now
            }
        }
    }
}
