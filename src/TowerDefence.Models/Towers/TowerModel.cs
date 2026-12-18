using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Towers;

public class TowerModel
{
    private readonly double _range; // tiles
    private readonly int _damage;
    private readonly double _reloadTime; // seconds between two shots
    private double _timeSinceLastShot; // seconds

    public TowerModel(double range, int damage, double fireRate, Position position)
    {
        _range = range;
        _damage = damage;
        _reloadTime = 1 / fireRate;
        _timeSinceLastShot = _reloadTime; // can shoot directly after creation
        Position = position;
    }

    public Position Position { get; }

    // Recomputes the enemies in range every tick instead of keeping a list per tower:
    // nothing to keep in sync when enemies die, leave range or reach the base
    public void Update(double deltaTime, IReadOnlyList<EnemyModel> enemies)
    {
        // Still reloading: no shot this tick
        _timeSinceLastShot += deltaTime;
        if (_timeSinceLastShot < _reloadTime)
            return;

        foreach (EnemyModel enemy in enemies)
        {
            if (Position.DistanceTo(enemy.Position) <= _range)
            {
                enemy.TakeDamage(_damage);
                _timeSinceLastShot = 0;
                return; // at most one shot per tick
            }
        }
    }
}
