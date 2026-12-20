using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Towers.Targeting;

public class WeakestTargeting : ITargetingStrategy
{
    public string Name => "Weakest";

    public EnemyModel? SelectTarget(Position towerPosition, IReadOnlyList<EnemyModel> candidates)
    {
        return candidates.MinBy(enemy => enemy.Health);
    }
}
