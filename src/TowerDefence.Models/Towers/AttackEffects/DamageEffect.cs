using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers.AttackEffects;

// Removes health from the enemy it is applied to (wrap it in an AreaEffect to hit a zone)
public class DamageEffect : IAttackEffect
{
    private readonly int _damage;

    public DamageEffect(int damage)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);

        _damage = damage;
    }

    public void Apply(EnemyModel target, IReadOnlyList<EnemyModel> enemies)
    {
        target.TakeDamage(_damage);
    }
}
