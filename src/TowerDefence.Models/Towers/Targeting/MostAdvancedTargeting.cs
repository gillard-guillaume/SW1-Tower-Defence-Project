using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Towers.Targeting;

public class MostAdvancedTargeting : ITargetingStrategy
{
    public string Name => "First";

    public EnemyModel? SelectTarget(Position towerPosition, IReadOnlyList<EnemyModel> candidates)
    {
        return candidates.MinBy(enemy => enemy.RemainingDistance);
    }
}
