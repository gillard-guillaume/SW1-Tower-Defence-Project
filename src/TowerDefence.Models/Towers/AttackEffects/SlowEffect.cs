using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers.AttackEffects;

public class SlowEffect : IAttackEffect
{
    private readonly double _speedFactor;
    private readonly double _duration;

    public SlowEffect(double speedFactor, double duration)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(speedFactor);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(speedFactor, 1);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(duration);

        _speedFactor = speedFactor;
        _duration = duration;
    }

    public void Apply(EnemyModel target, IReadOnlyList<EnemyModel> enemies)
    {
        target.SlowDown(_speedFactor, _duration);
    }
}
