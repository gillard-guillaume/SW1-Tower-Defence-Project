using TowerDefence.Models.Map;

namespace TowerDefence.Models.Enemies;

public partial class EnemyModel
{
    private readonly double _speed;
    private readonly IReadOnlyList<Position> _route;
    private int _nextPointIndex = 1;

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

    public double RemainingDistance // tiles
    {
        get
        {
            if (HasReachedBase)
                return 0;

            // From the enemy to its next point
            double total = Position.DistanceTo(_route[_nextPointIndex]);

            // Then every segment after it, up to the base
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

    public void Move(double deltaTime)
    {
        double remaining = _speed * deltaTime;

        while (remaining > 0 && _nextPointIndex < _route.Count)
        {
            Position target = _route[_nextPointIndex];
            double distance = Position.DistanceTo(target);

            if (distance > remaining)
            {
                // Target not reached this tick: move part of the way
                Position = StepTowards(target, remaining);
                return;
            }

            // Target reached: stand on it and keep the rest of the step for the next point
            Position = target;
            remaining -= distance;
            _nextPointIndex++;
        }
    }

    // Returns the point reached after moving at most maxStep toward target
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
