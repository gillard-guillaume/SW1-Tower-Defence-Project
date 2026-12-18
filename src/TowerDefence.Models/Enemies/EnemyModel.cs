using TowerDefence.Models.Map;

namespace TowerDefence.Models.Enemies;

public partial class EnemyModel
{
    private readonly double _speed;
    private readonly IReadOnlyList<Position> _route;
    private int _targetIndex = 1;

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
    public bool HasReachedBase => Position == _route[^1];

    public void TakeDamage(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        int newHealth = Health - amount;
        Health = (Health - amount) < 0 ? 0 : newHealth;
    }

    public void Move(double deltaTime)
    {
        double remaining = _speed * deltaTime;

        while (remaining > 0 && _targetIndex < _route.Count)
        {
            Position target = _route[_targetIndex];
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
            _targetIndex++;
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
