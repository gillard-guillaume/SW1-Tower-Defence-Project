using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;
using TowerDefence.Models.Towers.AttackEffects;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Towers;

public class TowerModel
{
    private readonly double _range;
    private readonly bool _canTargetFlying;
    private readonly double _reloadTime;
    private ITargetingStrategy _targeting;
    private readonly IAttackEffect _effect;
    private double _timeSinceLastShot;

    public TowerModel(
        double range,
        bool canTargetFlying,
        double fireRate,
        ITargetingStrategy targeting,
        IAttackEffect effect,
        Position position
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(range);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fireRate);
        ArgumentNullException.ThrowIfNull(targeting);
        ArgumentNullException.ThrowIfNull(effect);

        _range = range;
        _canTargetFlying = canTargetFlying;
        _reloadTime = 1 / fireRate;
        _targeting = targeting;
        _effect = effect;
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

        // Enemies the tower can reach: alive, in range, and not flying unless it can target flyers
        List<EnemyModel> inRange = enemies
            .Where(enemy => !enemy.IsDead)
            .Where(enemy => Position.DistanceTo(enemy.Position) <= _range)
            .Where(enemy => _canTargetFlying || !enemy.IsFlying)
            .ToList();

        // The strategy decides which one to shoot
        EnemyModel? target = _targeting.SelectTarget(Position, inRange);
        if (target is null)
            return;

        // The effect decides what the shot does
        _effect.Apply(target, enemies);
        _timeSinceLastShot = 0;
    }

    public void ChangeTargeting(ITargetingStrategy targeting)
    {
        ArgumentNullException.ThrowIfNull(targeting);
        _targeting = targeting;
    }
}
