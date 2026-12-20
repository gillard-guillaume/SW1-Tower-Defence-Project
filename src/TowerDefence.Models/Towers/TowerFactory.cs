using TowerDefence.Models.Map;
using TowerDefence.Models.Towers.AttackEffects;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Towers;

public static class TowerFactory
{
    public static TowerModel Create(TowerStats stats, Position position)
    {
        TowerLevel firstLevel = stats.Levels[0];

        return new(
            range: firstLevel.Range,
            canTargetFlying: stats.CanTargetFlying,
            fireRate: firstLevel.FireRate,
            targeting: new MostAdvancedTargeting(),
            effect: CreateEffect(firstLevel),
            position: position
        );
    }

    // The only switch on effect names: a new effect is added here and nowhere else
    private static IAttackEffect CreateEffect(TowerLevel towerLevel)
    {
        IAttackEffect effect = towerLevel.Effect switch
        {
            "damage" => new DamageEffect(towerLevel.Damage),
            "slow" => new SlowEffect(towerLevel.SlowFactor, towerLevel.SlowDuration),
            _ => throw new ArgumentException($"Unknown effect '{towerLevel.Effect}'"),
        };

        // Decorator: any effect can hit a zone, set by the data
        return towerLevel.AreaRadius > 0 ? new AreaEffect(effect, towerLevel.AreaRadius) : effect;
    }
}
