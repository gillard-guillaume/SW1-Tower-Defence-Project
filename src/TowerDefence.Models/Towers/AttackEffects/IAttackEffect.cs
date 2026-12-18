using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers.AttackEffects;

public interface IAttackEffect
{
    // target: the enemy chosen by the tower
    // enemies: all enemies on the map, only used by AreaEffect to find the ones near the target
    void Apply(EnemyModel target, IReadOnlyList<EnemyModel> enemies);
}
