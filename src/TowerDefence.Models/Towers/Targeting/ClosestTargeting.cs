using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Towers.Targeting;

public class ClosestTargeting : ITargetingStrategy
{
    public string Name => "Closest";

    public EnemyModel? SelectTarget(Position towerPosition, IReadOnlyList<EnemyModel> candidates)
    {
        return candidates.MinBy(enemy => towerPosition.DistanceTo(enemy.Position));
    }
}
