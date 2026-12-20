using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;
using TowerDefence.Models.Towers.AttackEffects;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Towers;

public class TowerModel
{
    private readonly TowerStats _towerStats;
    private ITargetingStrategy _targetingStrategy;
    private readonly IAttackEffect _effect;
    private double _timeSinceLastShot;

    public TowerModel(
        TowerStats towerStats,
        ITargetingStrategy targetingStrategy,
        IAttackEffect attackEffect,
        Position position
    )
    {
        ArgumentNullException.ThrowIfNull(towerStats);
        ArgumentOutOfRangeException.ThrowIfLessThan(towerStats.Levels.Count, 1);
        foreach (TowerLevel level in towerStats.Levels)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(level.Range);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(level.FireRate);
        }
        ArgumentNullException.ThrowIfNull(targetingStrategy);
        ArgumentNullException.ThrowIfNull(attackEffect);

        _towerStats = towerStats;
        _targetingStrategy = targetingStrategy;
        _effect = attackEffect;
        _timeSinceLastShot = ReloadTime; // can shoot directly after creation
        Position = position;
    }

    public TowerStats Stats => _towerStats;

    public int Level { get; private set; } = 1;

    public Position Position { get; }

    // Range and reload time come from the current level, so an upgrade changes them
    private TowerLevel CurrentLevel => _towerStats.Levels[Level - 1];

    private double ReloadTime => 1 / CurrentLevel.FireRate;

    // Recomputes the enemies in range every tick instead of keeping a list per tower:
    // nothing to keep in sync when enemies die, leave range or reach the base
    public void Update(double deltaTime, IReadOnlyList<EnemyModel> enemies)
    {
        // Still reloading: no shot this tick
        _timeSinceLastShot += deltaTime;
        if (_timeSinceLastShot < ReloadTime)
            return;

        // Enemies the tower can reach: alive, in range, and not flying unless it can target flyers
        List<EnemyModel> inRange = enemies
            .Where(enemy => !enemy.IsDead)
            .Where(enemy => Position.DistanceTo(enemy.Position) <= CurrentLevel.Range)
            .Where(enemy => _towerStats.CanTargetFlying || !enemy.IsFlying)
            .ToList();

        // The strategy decides which one to shoot
        EnemyModel? target = _targetingStrategy.SelectTarget(Position, inRange);
        if (target is null)
            return;

        // The effect decides what the shot does
        _effect.Apply(target, enemies);
        _timeSinceLastShot = 0;
    }

    public void ChangeTargeting(ITargetingStrategy targetingStrategy)
    {
        ArgumentNullException.ThrowIfNull(targetingStrategy);
        _targetingStrategy = targetingStrategy;
    }
}
