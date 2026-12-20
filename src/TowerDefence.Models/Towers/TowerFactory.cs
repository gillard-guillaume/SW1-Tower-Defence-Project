using TowerDefence.Models.Map;
using TowerDefence.Models.Towers.AttackEffects;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.Models.Towers;

// No interface: no test needs a fake tower factory, the real one only builds objects
public static class TowerFactory
{
    public static TowerModel Create(TowerStats towerStats, Position position) =>
        new(
            towerStats: towerStats,
            targetingStrategy: new MostAdvancedTargeting(),
            attackEffect: CreateAttackEffect(towerStats.AttackEffect, towerStats.Levels[0]),
            position: position
        );

    // The only switch on effect names: a new effect is added here and nowhere else
    public static IAttackEffect CreateAttackEffect(string attackEffectName, TowerLevel level)
    {
        IAttackEffect attackEffect = (
            attackEffectName switch
            {
                "damage" => new DamageEffect(level.Damage),
                "slow" => new SlowEffect(level.SlowFactor, level.SlowDuration),
                _ => throw new ArgumentException($"Unknown attack effect '{attackEffectName}'"),
            }
        );

        // Wraps the effect in the AreaEffect decorator when the level has a radius
        return (level.AreaRadius > 0)
            ? new AreaEffect(attackEffect, level.AreaRadius)
            : attackEffect;
    }
}
