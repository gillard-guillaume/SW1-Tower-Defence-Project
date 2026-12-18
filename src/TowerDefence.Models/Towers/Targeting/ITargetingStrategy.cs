using TowerDefence.Models.Enemies;
using TowerDefence.Models.Map;

namespace TowerDefence.Models.Towers.Targeting;

// Picks which enemy a tower shoots at, among the enemies in range
public interface ITargetingStrategy
{
    // Return type: an enemy, or null
    EnemyModel? SelectTarget(Position towerPosition, IReadOnlyList<EnemyModel> candidates);
}
