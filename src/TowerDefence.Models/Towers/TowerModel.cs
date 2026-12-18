using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Towers;

public class TowerModel
{
    private readonly double _range; // tiles
    private readonly int _damage;
    private readonly double _reloadTime; // seconds between two shots
    private double _timeSinceLastShot; // seconds
    private ITargetingStrategy _targeting;

    public TowerModel(
        double range,
        int damage,
        double fireRate,
        ITargetingStrategy targeting,
        Position position
    )
    {
        _range = range;
        _damage = damage;
        _reloadTime = 1 / fireRate;
        _targeting = targeting;
        _timeSinceLastShot = _reloadTime; // can shoot directly after creation
        Position = position;
    }

    public Position Position { get; }

    // Recomputes the enemies in range every tick instead of keeping a list per tower:
    // nothing to keep in sync when enemies die, leave range or reach the base

    public void Update(double deltaTime, IReadOnlyList<EnemyModel> enemies)
    {
        _timeSinceLastShot += deltaTime;
        // Still reloading: no shot this tick
        if (_timeSinceLastShot < _reloadTime)
            return;

        // Enemies the tower can reach
        List<EnemyModel> inRange = enemies
            .Where(enemy => Position.DistanceTo(enemy.Position) <= _range)
            .ToList();

        // The strategy decides which one to shoot
        EnemyModel? target = _targeting.SelectTarget(Position, inRange);
        if (target is null)
            return;

        target.TakeDamage(_damage);
        _timeSinceLastShot = 0;
    }

    public void ChangeTargeting(ITargetingStrategy targeting)
    {
        ArgumentNullException.ThrowIfNull(targeting);
        _targeting = targeting;
    }
}
