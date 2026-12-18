using TowerDefence.Models.Map;

namespace TowerDefence.Models.Enemies;

public partial class EnemyModel
{
    private readonly double _speed;
    private readonly IReadOnlyList<Position> _route;
    private int _nextPointIndex = 1;
    private double _speedFactor = 1;
    private double _slowTimeLeft;

    public EnemyModel(double speed, IReadOnlyList<Position> route, int maxHealth)
    {
        _speed = speed;
        _route = route;
        Health = maxHealth;
        Position = route[0];
    }

    public int Health { get; private set; }
    public bool IsDead => Health <= 0;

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

    public void TakeDamage(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        int newHealth = Health - amount;
        Health = (Health - amount) < 0 ? 0 : newHealth;
    }

    public void SlowDown(double speedFactor, double duration)
    {
        _speedFactor = speedFactor;
        _slowTimeLeft = duration;
    }

    public void Move(double deltaTime)
    {
        double speed = _slowTimeLeft > 0 ? _speed * _speedFactor : _speed;
        _slowTimeLeft -= deltaTime;

        double remaining = speed * deltaTime;

        while (remaining > 0 && _nextPointIndex < _route.Count)
        {
            Position target = _route[_nextPointIndex];
            double distance = Position.DistanceTo(target);

            if (distance > remaining)
            {
                Position = StepTowards(target, remaining);
                return;
            }

            Position = target;
            remaining -= distance;
            _nextPointIndex++;
        }
    }

    private Position StepTowards(Position target, double maxStep)
    {
        double distance = Position.DistanceTo(target);
        if (distance <= maxStep)
            return target;

        double dx = target.X - Position.X;
        double dy = target.Y - Position.Y;
        return new Position(
            Position.X + dx / distance * maxStep,
            Position.Y + dy / distance * maxStep
        );
    }
}
