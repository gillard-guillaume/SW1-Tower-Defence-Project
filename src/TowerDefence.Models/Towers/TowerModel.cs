using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;
using TowerDefence.Models.Towers.AttackEffects;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Towers;

public class TowerModel
{
    private readonly TowerStats _towerStats;
    private ITargetingStrategy _targetingStrategy;
    private IAttackEffect _attackEffect;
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
        _attackEffect = attackEffect;
        _timeSinceLastShot = ReloadTime; // can shoot directly after creation
        Position = position;
    }

    public TowerStats Stats => _towerStats;

    public int Level { get; private set; } = 1;

    public Position Position { get; }

    public string TargetingStrategyName => _targetingStrategy.Name;

    private TowerLevel CurrentLevel => _towerStats.Levels[Level - 1];
    private double ReloadTime => 1 / CurrentLevel.FireRate;

    // Null at last level
    public TowerLevel? NextLevel =>
        (Level < _towerStats.Levels.Count) ? _towerStats.Levels[Level] : null;

    // Gold spent on the tower so far
    public int TotalCost => _towerStats.Levels.Take(Level).Sum(level => level.Cost);
    public int SellValue => TotalCost / 2;

    public void Update(double deltaTime, IReadOnlyList<EnemyModel> enemies)
    {
        _timeSinceLastShot += deltaTime;
        if (_timeSinceLastShot < ReloadTime)
            return;

        List<EnemyModel> inRange = enemies
            .Where(enemy => !enemy.IsDead)
            .Where(enemy => Position.DistanceTo(enemy.Position) <= CurrentLevel.Range)
            .Where(enemy => _towerStats.CanTargetFlyingEnemies || !enemy.IsFlying)
            .ToList();

        EnemyModel? target = _targetingStrategy.SelectTarget(Position, inRange);
        if (target is null)
            return;

        // The effect decides what the shot does
        _attackEffect.Apply(target, enemies);
        _timeSinceLastShot = 0;
    }

    public void ChangeTargeting(ITargetingStrategy targetingStrategy)
    {
        ArgumentNullException.ThrowIfNull(targetingStrategy);
        _targetingStrategy = targetingStrategy;
    }

    // Next level: range and fire rate follow, the effect need to be updgraded too
    public void Upgrade(IAttackEffect attackEffect)
    {
        ArgumentNullException.ThrowIfNull(attackEffect);
        if (NextLevel is null)
            throw new InvalidOperationException("The tower is already at its last level");

        Level++;
        _attackEffect = attackEffect;
    }
}
