using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers.AttackEffects;

// Decorator design pattern: wraps another effect and applies it to every enemy near the target
public class AreaEffect : IAttackEffect
{
    private readonly IAttackEffect _wrappedEffect;
    private readonly double _radius;

    public AreaEffect(IAttackEffect wrappedEffect, double radius)
    {
        ArgumentNullException.ThrowIfNull(wrappedEffect);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radius);

        _wrappedEffect = wrappedEffect;
        _radius = radius;
    }

    public void Apply(EnemyModel target, IReadOnlyList<EnemyModel> enemies)
    {
        foreach (EnemyModel enemy in enemies)
        {
            if (target.Position.DistanceTo(enemy.Position) <= _radius)
                _wrappedEffect.Apply(enemy, enemies);
        }
    }
}
