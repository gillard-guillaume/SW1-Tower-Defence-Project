using TowerDefence.Models.Combat;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Enemies;

public class EnemyModel
{
    private readonly double _speed;
    private readonly IReadOnlyList<Position> _route;
    private readonly HealthPoints _healthPoints;
    private readonly double _damageResistance;
    private readonly double _slowResistance;
    private int _nextPointIndex = 1;
    private double _speedFactor = 1;
    private double _slowTimeLeft;

    public EnemyModel(
        double speed,
        IReadOnlyList<Position> route,
        bool isFlying,
        int maxHealth,
        int bounty,
        int damageToBase,
        double damageResistance = 0,
        double slowResistance = 0
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(speed);
        ArgumentNullException.ThrowIfNull(route);
        ArgumentOutOfRangeException.ThrowIfLessThan(route.Count, 2);
        ArgumentOutOfRangeException.ThrowIfNegative(bounty);
        ArgumentOutOfRangeException.ThrowIfNegative(damageToBase);
        // A resistance is a share between 0 (none) and 1 (immune)
        ArgumentOutOfRangeException.ThrowIfNegative(damageResistance);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(damageResistance, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(slowResistance);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(slowResistance, 1);

        _speed = speed;
        _route = route;
        _healthPoints = new HealthPoints(maxHealth);
        IsFlying = isFlying;
        Position = route[0];
        Bounty = bounty;
        DamageToBase = damageToBase;
        _damageResistance = damageResistance;
        _slowResistance = slowResistance;
    }

    public bool IsFlying { get; }

    public int Health => _healthPoints.Current;
    public bool IsDead => _healthPoints.IsDepleted;

    public bool IsSlowed => _slowTimeLeft > 0;

    public Position Position { get; private set; }
    public bool HasReachedBase => _nextPointIndex >= _route.Count;

    public double RemainingDistance
    {
        get
        {
            if (HasReachedBase)
                return 0;

            double total = Position.DistanceTo(_route[_nextPointIndex]);

            for (int i = _nextPointIndex; i < _route.Count - 1; i++)
                total += _route[i].DistanceTo(_route[i + 1]);

            return total;
        }
    }
    public int Bounty { get; }
    public int DamageToBase { get; }

    public void TakeDamage(int amount) =>
        _healthPoints.TakeDamage((int)Math.Round(amount * (1 - _damageResistance)));

    public void SlowDown(double speedFactor, double duration)
    {
        _speedFactor = 1 - (1 - speedFactor) * (1 - _slowResistance);
        _slowTimeLeft = duration;
    }

    public void Move(double deltaTime)
    {
        double speed = _slowTimeLeft > 0 ? _speed * _speedFactor : _speed;
        _slowTimeLeft -= deltaTime;

        double remaining = speed * deltaTime;

        while (remaining > 0 && _nextPointIndex < _route.Count)
        {
            Position nextPoint = _route[_nextPointIndex];
            double distance = Position.DistanceTo(nextPoint);

            if (distance > remaining)
            {
                Position = StepTowards(nextPoint, remaining);
                return;
            }

            Position = nextPoint;
            remaining -= distance;
            _nextPointIndex++;
        }
    }

    private Position StepTowards(Position nextPoint, double maxStep)
    {
        double distance = Position.DistanceTo(nextPoint);
        if (distance <= maxStep)
            return nextPoint;

        double dx = nextPoint.X - Position.X;
        double dy = nextPoint.Y - Position.Y;
        return new Position(
            Position.X + dx / distance * maxStep,
            Position.Y + dy / distance * maxStep
        );
    }
}
